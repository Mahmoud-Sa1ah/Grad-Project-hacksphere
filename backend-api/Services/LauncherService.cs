using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data;
using PentestHub.API.Hubs;
using PentestHub.API.Data.DTOs;
using PentestHub.API.Data.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace PentestHub.API.Services;

public class LauncherService : ILauncherService
{
    private readonly IHubContext<LauncherHub> _hubContext;
    private readonly IServiceScopeFactory _scopeFactory;
    private static readonly System.Collections.Generic.HashSet<string> ConnectedLaunchers = new();
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<int, System.Diagnostics.Process> RunningProcesses = new();

    // ═══════════════════════════════════════════════════════════
    // Security Constants
    // ═══════════════════════════════════════════════════════════
    private const int DEFAULT_TIMEOUT_MINUTES = 5;
    private const long MAX_OUTPUT_BYTES = 5 * 1024 * 1024; // 5MB max output
    private const string TRUSTED_REGISTRY = "pentesthub/";

    public LauncherService(
        IHubContext<LauncherHub> hubContext,
        IServiceScopeFactory scopeFactory)
    {
        _hubContext = hubContext;
        _scopeFactory = scopeFactory;
    }

    public async Task LaunchToolAsync(int scanId, int userId, string toolName, string dockerImage, string arguments, string? dockerNetworkName = null)
    {
        _ = Task.Run(async () =>
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                try
                {
                    // ── STEP 0: Validate Docker Image Trust ──
                    ValidateDockerImage(dockerImage);

                    // Update Status to Running
                    var scan = await context.ScanHistory.FindAsync(scanId);
                    if (scan != null)
                    {
                        scan.Status = ScanStatus.Running;
                        await context.SaveChangesAsync();
                    }

                    // ── STEP 1: Resolve Image Digest (immutable snapshot) ──
                    var imageDigest = await GetImageDigestAsync(dockerImage);
                    if (scan != null)
                    {
                        scan.DockerImageDigest = imageDigest;
                        await context.SaveChangesAsync();
                    }

                    // Generate unique container name
                    var containerName = $"scan-{scanId}-{Guid.NewGuid().ToString().Substring(0, 8)}";

                    // ── STEP 2: Sanitize arguments (defense in depth) ──
                    var sanitizedArguments = SanitizeArguments(arguments);

                    // ── STEP 3: Build hardened Docker command ──
                    var securityFlags = new StringBuilder();
                    securityFlags.Append("--cap-drop=ALL ");
                    securityFlags.Append("--security-opt=no-new-privileges ");
                    securityFlags.Append("--memory=\"512m\" ");
                    securityFlags.Append("--cpus=\"0.5\" ");
                    securityFlags.Append("--read-only ");
                    securityFlags.Append("--tmpfs /tmp:rw,noexec,nosuid,size=100m ");
                    securityFlags.Append("--dns 8.8.8.8 ");
                    securityFlags.Append("--user 1000:1000 "); // Non-root
                    securityFlags.Append("--pids-limit 100 ");

                    // Dynamic Network Selection
                    if (!string.IsNullOrEmpty(dockerNetworkName))
                    {
                        // Lab Network: Connect to the user's isolated lab network
                        securityFlags.Append($"--network={dockerNetworkName} ");
                    }
                    else
                    {
                        // Standard Network: Use bridge or none
                        var networkTools = new[] { "SQLMap", "ffuf", "Dalfox", "WhatWeb", "TestSSL",
                            "Subfinder", "Amass", "TheHarvester", "dig", "dnsrecon", "graphql-checker",
                            "openapi-parser", "Trivy", "Nmap" };

                        if (networkTools.Any(t => t.Equals(toolName, StringComparison.OrdinalIgnoreCase)))
                        {
                            securityFlags.Append("--network=bridge ");
                        }
                        else
                        {
                            securityFlags.Append("--network=none ");
                        }
                    }

                    // Nmap needs NET_RAW for SYN scans
                    if (toolName.Equals("Nmap", StringComparison.OrdinalIgnoreCase))
                    {
                        securityFlags.Append("--cap-add=NET_RAW ");
                    }

                    var dockerArgs = $"run --rm --name {containerName} {securityFlags}{dockerImage} {sanitizedArguments}";

                    var processStartInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
                        Arguments = dockerArgs,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };

                    using var process = new System.Diagnostics.Process();
                    process.StartInfo = processStartInfo;

                    RunningProcesses.TryAdd(scanId, process);

                    // Update DB with ContainerId
                    if (scan != null)
                    {
                        scan.ContainerId = containerName;
                        await context.SaveChangesAsync();
                    }

                    var fullOutputBuilder = new StringBuilder();   // HTML-escaped for frontend + DB
                    var rawOutputBuilder = new StringBuilder();    // Raw (ANSI-stripped only) for AI
                    long currentOutputSize = 0;
                    bool outputTruncated = false;

                    // ── STEP 4: Capture output with size limits and sanitization ──
                    process.OutputDataReceived += async (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data) && !outputTruncated)
                        {
                            var trimmed = e.Data.TrimStart();

                            // Skip noisy Nmap service fingerprint lines
                            if (trimmed.StartsWith("SF:") || trimmed.StartsWith("SF-Port") ||
                                trimmed.Contains("submit.cgi?new-service") ||
                                trimmed.StartsWith("1 service unrecognized despite"))
                                return;

                            var sanitizedLine = SanitizeOutput(e.Data) + Environment.NewLine;
                            var rawLine = StripAnsi(e.Data) + Environment.NewLine; // Raw for AI
                            var lineBytes = Encoding.UTF8.GetByteCount(sanitizedLine);

                            if (currentOutputSize + lineBytes > MAX_OUTPUT_BYTES)
                            {
                                outputTruncated = true;
                                var truncMsg = $"{Environment.NewLine}[!] OUTPUT TRUNCATED: Maximum output size ({MAX_OUTPUT_BYTES / (1024 * 1024)}MB) reached.{Environment.NewLine}";
                                lock (fullOutputBuilder) { fullOutputBuilder.Append(truncMsg); }
                                lock (rawOutputBuilder) { rawOutputBuilder.Append(truncMsg); }
                                await _hubContext.Clients.Group($"scan-{scanId}").SendAsync("ScanOutput", new { ScanId = scanId, Output = truncMsg });
                                return;
                            }

                            Interlocked.Add(ref currentOutputSize, lineBytes);
                            lock (fullOutputBuilder) { fullOutputBuilder.Append(sanitizedLine); }
                            lock (rawOutputBuilder) { rawOutputBuilder.Append(rawLine); }
                            await _hubContext.Clients.Group($"scan-{scanId}").SendAsync("ScanOutput", new { ScanId = scanId, Output = sanitizedLine });
                            await UpdateScanOutput(scanId, sanitizedLine);
                        }
                    };

                    process.ErrorDataReceived += async (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data) && !outputTruncated)
                        {
                            var line = e.Data;

                            // Skip noisy progress and banner lines from tools like ffuf
                            if (line.Contains(":: Progress:") ||
                                line.Contains(":: Job ["))
                                return;

                            var sanitizedLine = SanitizeOutput(line) + Environment.NewLine;
                            var rawLine = StripAnsi(line) + Environment.NewLine; // Raw for AI
                            var lineBytes = Encoding.UTF8.GetByteCount(sanitizedLine);

                            if (currentOutputSize + lineBytes > MAX_OUTPUT_BYTES)
                            {
                                outputTruncated = true;
                                return;
                            }

                            Interlocked.Add(ref currentOutputSize, lineBytes);
                            lock (fullOutputBuilder) { fullOutputBuilder.Append(sanitizedLine); }
                            lock (rawOutputBuilder) { rawOutputBuilder.Append(rawLine); }
                            await _hubContext.Clients.Group($"scan-{scanId}").SendAsync("ScanOutput", new { ScanId = scanId, Output = sanitizedLine });
                            await UpdateScanOutput(scanId, sanitizedLine);
                        }
                    };

                    process.Start();
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();

                    // ── STEP 5: Timeout enforcement ──
                    var timeoutSetting = await context.Set<SystemSettings>()
                        .FirstOrDefaultAsync(s => s.Key == SystemSettings.Keys.ScanTimeoutMinutes);
                    var timeoutMinutes = int.TryParse(timeoutSetting?.Value, out var tm) ? tm : DEFAULT_TIMEOUT_MINUTES;

                    using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(timeoutMinutes));
                    try
                    {
                        await process.WaitForExitAsync(cts.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        // Timeout reached - kill the container
                        try { process.Kill(true); } catch { }
                        await ForceStopContainerAsync(containerName);

                        var timeoutMsg = $"{Environment.NewLine}[!] SCAN TIMEOUT: Killed after {timeoutMinutes} minutes.{Environment.NewLine}";
                        lock (fullOutputBuilder) { fullOutputBuilder.Append(timeoutMsg); }
                        lock (rawOutputBuilder) { rawOutputBuilder.Append(timeoutMsg); }
                        await _hubContext.Clients.Group($"scan-{scanId}").SendAsync("ScanOutput", new { ScanId = scanId, Output = timeoutMsg });
                        await UpdateScanOutput(scanId, timeoutMsg);

                        var timeoutScan = await context.ScanHistory.FindAsync(scanId);
                        if (timeoutScan != null)
                        {
                            timeoutScan.Status = ScanStatus.Failed;
                            await context.SaveChangesAsync();
                        }

                        RunningProcesses.TryRemove(scanId, out _);
                        await HandleScanCompleteAsync(scanId, userId, fullOutputBuilder.ToString(), rawOutputBuilder.ToString());
                        return;
                    }

                    RunningProcesses.TryRemove(scanId, out _);

                    // Process complete
                    if (process.ExitCode != 0)
                    {
                        var failMsg = $"Process exited with code {process.ExitCode}";
                        await UpdateScanOutput(scanId, failMsg);
                    }

                    // Update Status
                    var finalScan = await context.ScanHistory.FindAsync(scanId);
                    if (finalScan != null)
                    {
                        finalScan.Status = process.ExitCode == 0 ? ScanStatus.Completed : ScanStatus.Failed;
                        await context.SaveChangesAsync();
                    }

                    // ── STEP 6: Write audit log entry as Completed ──
                    var auditComplete = new AuditLog
                    {
                        UserId = userId,
                        ToolId = finalScan?.ToolId ?? 0,
                        Target = finalScan?.Target ?? "",
                        Mode = finalScan?.ScanMode ?? "Safe",
                        ContainerId = containerName,
                        DockerImageDigest = imageDigest,
                        Status = process.ExitCode == 0 ? "Completed" : "Failed",
                        Timestamp = DateTime.UtcNow
                    };
                    context.Set<AuditLog>().Add(auditComplete);
                    await context.SaveChangesAsync();

                    await HandleScanCompleteAsync(scanId, userId, fullOutputBuilder.ToString(), rawOutputBuilder.ToString());
                }
                catch (Exception ex)
                {
                    var errorMsg = $"FAILED TO LAUNCH DOCKER TOOL: {ex.Message}";
                    await UpdateScanOutput(scanId, errorMsg);
                    await _hubContext.Clients.Group($"scan-{scanId}").SendAsync("ScanOutput", new { ScanId = scanId, Output = errorMsg });

                    var failedScan = await context.ScanHistory.FindAsync(scanId);
                    if (failedScan != null)
                    {
                        failedScan.Status = ScanStatus.Failed;
                        await context.SaveChangesAsync();
                    }
                }
            }
        });
        await Task.CompletedTask;
    }


    // ═══════════════════════════════════════════════════════════
    // Docker Image Trust Validation
    // ═══════════════════════════════════════════════════════════
    private static void ValidateDockerImage(string imageName)
    {
        if (string.IsNullOrWhiteSpace(imageName))
            throw new InvalidOperationException("SECURITY: Docker image name cannot be empty.");

        // Must come from our trusted registry prefix
        if (!imageName.StartsWith(TRUSTED_REGISTRY, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"SECURITY: Untrusted Docker image '{imageName}'. Only images from '{TRUSTED_REGISTRY}' are allowed.");
        }

        // Block registry traversal
        if (imageName.Contains("..") || imageName.Contains("//"))
        {
            throw new InvalidOperationException("SECURITY: Docker image name contains suspicious characters.");
        }
    }


    // ═══════════════════════════════════════════════════════════
    // Docker Image Digest Resolution
    // ═══════════════════════════════════════════════════════════
    private static async Task<string> GetImageDigestAsync(string imageName)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
                Arguments = $"inspect --format=\"{{{{.Id}}}}\" {imageName}",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var proc = System.Diagnostics.Process.Start(psi);
            if (proc != null)
            {
                var output = await proc.StandardOutput.ReadToEndAsync();
                await proc.WaitForExitAsync();
                return output.Trim();
            }
        }
        catch { /* fallback gracefully */ }

        return "unknown";
    }


    // ═══════════════════════════════════════════════════════════
    // Argument Sanitization (defense in depth)
    // ═══════════════════════════════════════════════════════════
    private string SanitizeArguments(string arguments)
    {
        if (string.IsNullOrEmpty(arguments)) return string.Empty;

        // Block injection of dangerous docker run/exec flags
        string[] forbidden = {
            "--privileged", "--mount", "-v ", "--volume", "--cap-add",
            "--security-opt", "--pid", "--network", "--userns", "--uts",
            "--ipc", "--device", "--entrypoint", "--privileged",
            "docker", "kubectl", "/bin/sh", "/bin/bash", "$(", "`",
            "&&", "||", ";", "|", ">", "<", ">>", "<<",
            "${", "\\n", "\\r"
        };

        foreach (var flag in forbidden)
        {
            if (arguments.Contains(flag, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Security Policy Violation: Forbidden pattern '{flag}' detected in tool arguments.");
            }
        }

        return arguments;
    }


    // ═══════════════════════════════════════════════════════════
    // ANSI Stripping (raw text for AI — no HTML escaping)
    // ═══════════════════════════════════════════════════════════
    private static string StripAnsi(string line)
    {
        if (string.IsNullOrEmpty(line)) return string.Empty;
        var cleaned = Regex.Replace(line, @"\x1B\[[0-9;]*[a-zA-Z]", "");
        if (cleaned.Length > 4096)
            cleaned = cleaned.Substring(0, 4096) + "... [LINE TRUNCATED]";
        return cleaned;
    }

    // ═══════════════════════════════════════════════════════════
    // Output Sanitization (ANSI-stripped, no HTML escaping)
    // Angular's {{ }} template syntax auto-escapes HTML, so we
    // must NOT double-escape here or '&' becomes literal '&amp;'.
    // ═══════════════════════════════════════════════════════════
    private static string SanitizeOutput(string line)
    {
        if (string.IsNullOrEmpty(line)) return string.Empty;

        // Strip ANSI escape codes + truncate long lines
        return StripAnsi(line);
    }


    // ═══════════════════════════════════════════════════════════
    // Force stop container
    // ═══════════════════════════════════════════════════════════
    private static async Task ForceStopContainerAsync(string containerName)
    {
        try
        {
            var stopInfo = new System.Diagnostics.ProcessStartInfo
            {
                FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
                Arguments = $"kill {containerName}",
                CreateNoWindow = true,
                UseShellExecute = false
            };
            var proc = System.Diagnostics.Process.Start(stopInfo);
            if (proc != null) await proc.WaitForExitAsync();
        }
        catch { /* Best effort */ }
    }


    public async Task StopToolAsync(int scanId)
    {
        if (RunningProcesses.TryRemove(scanId, out var process))
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill(true);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error killing docker cli process {scanId}: {ex.Message}");
            }
        }

        using (var scope = _scopeFactory.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var scan = await context.ScanHistory.FindAsync(scanId);

            if (scan != null)
            {
                scan.Status = ScanStatus.Stopped;
                await context.SaveChangesAsync();

                if (!string.IsNullOrEmpty(scan.ContainerId))
                {
                    await ForceStopContainerAsync(scan.ContainerId);
                }
            }

            await UpdateScanOutput(scanId, $"{Environment.NewLine}[!] PROCESS STOPPED BY USER.{Environment.NewLine}");
            await _hubContext.Clients.Group($"scan-{scanId}").SendAsync("ScanOutput", new { ScanId = scanId, Output = $"{Environment.NewLine}[!] PROCESS STOPPED BY USER.{Environment.NewLine}" });
        }
    }

    public async Task SendCommandAsync(int scanId, string toolName, string target, string arguments)
    {
        await Task.CompletedTask;
    }

    public Task<bool> IsLauncherConnectedAsync()
    {
        return Task.FromResult(ConnectedLaunchers.Count > 0);
    }

    public async Task UpdateScanOutput(int scanId, string output)
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var scan = await context.ScanHistory.FindAsync(scanId);
            if (scan != null)
            {
                scan.RawOutput = (scan.RawOutput ?? "") + output;
                await context.SaveChangesAsync();
            }
        }
    }

    public static void RegisterLauncher(string connectionId)
    {
        ConnectedLaunchers.Add(connectionId);
    }

    public static void UnregisterLauncher(string connectionId)
    {
        ConnectedLaunchers.Remove(connectionId);
    }

    public async Task HandleScanCompleteAsync(int scanId, int userId, string fullOutput, string? rawOutputForAI = null)
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var aiService = scope.ServiceProvider.GetRequiredService<IAIService>();
            var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

            var scan = await context.ScanHistory
                .Include(s => s.Tool)
                .FirstOrDefaultAsync(s => s.ScanId == scanId);

            if (scan != null)
            {
                scan.RawOutput = fullOutput; // HTML-escaped stored in DB for frontend display
                await context.SaveChangesAsync();

                // Generate AI analysis
                // Send raw (un-escaped) output to AI to save tokens and improve analysis
                var outputForAI = rawOutputForAI ?? fullOutput;

                // Determine target type for AI context awareness
                var targetType = scan.ResolvedIP == "targetlab" ? "Lab" : "Verified";

                var aiAnalysis = await aiService.AnalyzeScanOutputAsync(new AIAnalyzeDto
                {
                    RawOutput = outputForAI,
                    Tool = scan.Tool?.ToolName ?? "Unknown",
                    Target = scan.Target,
                    TargetType = targetType
                }, userId);

                scan.AISummary = aiAnalysis.Summary;
                scan.AINextSteps = aiAnalysis.NextSteps;
                scan.VulnerabilityCount = aiAnalysis.VulnerabilityCount;
                await context.SaveChangesAsync();

                // Send notification
                await notificationService.CreateNotificationAsync(
                    userId,
                    $"Scan Complete: {scan.Tool?.ToolName}",
                    $"AI analysis ready for scan on {scan.Target}"
                );

                // Notify via SignalR
                await _hubContext.Clients.User(userId.ToString()).SendAsync("ScanComplete", new
                {
                    ScanId = scanId,
                    Summary = aiAnalysis.Summary,
                    NextSteps = aiAnalysis.NextSteps
                });
            }
        }
    }
}
