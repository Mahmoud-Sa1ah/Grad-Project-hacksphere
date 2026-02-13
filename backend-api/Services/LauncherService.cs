using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data;
using PentestHub.API.Hubs;
using PentestHub.API.Data.DTOs;
using PentestHub.API.Data.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;

namespace PentestHub.API.Services;

public class LauncherService : ILauncherService
{
    private readonly IHubContext<LauncherHub> _hubContext;
    private readonly IServiceScopeFactory _scopeFactory;
    private static readonly System.Collections.Generic.HashSet<string> ConnectedLaunchers = new();
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<int, System.Diagnostics.Process> RunningProcesses = new();

    public LauncherService(
        IHubContext<LauncherHub> hubContext,
        IServiceScopeFactory scopeFactory)
    {
        _hubContext = hubContext;
        _scopeFactory = scopeFactory;
    }

    public async Task LaunchToolAsync(int scanId, int userId, string toolName, string executablePath, string arguments)
    {
        _ = Task.Run(async () =>
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                
                try
                {
                    // Update Status to Running
                    var scan = await context.ScanHistory.FindAsync(scanId);
                    if (scan != null)
                    {
                        scan.Status = ScanStatus.Running;
                        await context.SaveChangesAsync();
                    }

                    // Determine Docker Image
                    // For now, simpler mapping or use toolName directly if image exists
                    // In a real scenario, we'd pull from Tool.DockerImage
                    // Defaulting to "alpine" or specific images we created
                    string imageName = "alpine"; 
                    if (toolName.Equals("Nmap", StringComparison.OrdinalIgnoreCase))
                        imageName = "nmap-tool"; // Assumed built image name
                    else if (toolName.Equals("SQLMap", StringComparison.OrdinalIgnoreCase))
                        imageName = "sqlmap-tool";

                    // Generate unique container name
                    var containerName = $"scan-{scanId}-{Guid.NewGuid().ToString().Substring(0, 8)}";
                    
                    // Construct Docker command with security hardening
                    string securityFlags = "--cap-drop=ALL --security-opt=no-new-privileges --memory=\"512m\" --cpus=\"1.0\"";
                    
                    // Nmap needs NET_RAW for SYN scans (-sS)
                    if (toolName.Equals("Nmap", StringComparison.OrdinalIgnoreCase))
                        securityFlags += " --cap-add=NET_RAW";

                    // SANITIZATION: Block dangerous docker flags in arguments
                    var sanitizedArguments = SanitizeArguments(arguments);

                    var dockerArgs = $"run --rm --name {containerName} {securityFlags} {imageName} {sanitizedArguments}";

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
                    
                    // Store process (which is the docker cli client, not the container itself, but good enough for tracking)
                    RunningProcesses.TryAdd(scanId, process);
                    
                    // Update DB with ContainerId (Name)
                    if (scan != null)
                    {
                        scan.ContainerId = containerName;
                        await context.SaveChangesAsync();
                    }

                    var fullOutputBuilder = new System.Text.StringBuilder();

                    process.OutputDataReceived += async (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data))
                        {
                            var line = e.Data + Environment.NewLine;
                            lock(fullOutputBuilder) { fullOutputBuilder.Append(line); }
                            // Stream to UI via SignalR
                            await _hubContext.Clients.All.SendAsync("ScanOutput", new { ScanId = scanId, Output = line });
                            // Determine if we should optimize DB writes (buffering) - for now direct
                            await UpdateScanOutput(scanId, line);
                        }
                    };

                    process.ErrorDataReceived += async (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data))
                        {
                            var line = "ERROR: " + e.Data + Environment.NewLine;
                            lock(fullOutputBuilder) { fullOutputBuilder.Append(line); }
                            await _hubContext.Clients.All.SendAsync("ScanOutput", new { ScanId = scanId, Output = line });
                            await UpdateScanOutput(scanId, line);
                        }
                    };

                    process.Start();
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();

                    await process.WaitForExitAsync();
                    
                    RunningProcesses.TryRemove(scanId, out _);

                    // Process complete
                    // Verify if it failed
                    if (process.ExitCode != 0)
                    {
                        var failMsg = $"Process exited with code {process.ExitCode}";
                        await UpdateScanOutput(scanId, failMsg);
                    }

                    // Update Status to Completed/Failed
                    // Refetch scan as context might be stale or disposed if long running
                    // Actually we are in the same scope
                    var finalScan = await context.ScanHistory.FindAsync(scanId);
                    if (finalScan != null)
                    {
                        finalScan.Status = process.ExitCode == 0 ? ScanStatus.Completed : ScanStatus.Failed;
                        await context.SaveChangesAsync();
                    }

                    await HandleScanCompleteAsync(scanId, userId, fullOutputBuilder.ToString());
                }
                catch (Exception ex)
                {
                    var errorMsg = $"FAILED TO LAUNCH DOCKER TOOL: {ex.Message}";
                    await UpdateScanOutput(scanId, errorMsg);
                    await _hubContext.Clients.All.SendAsync("ScanOutput", new { ScanId = scanId, Output = errorMsg });
                    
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

    private string SanitizeArguments(string arguments)
    {
        if (string.IsNullOrEmpty(arguments)) return string.Empty;

        // Block injection of dangerous docker run/exec flags
        string[] forbidden = { 
            "--privileged", "--mount", "-v ", "--volume", "--cap-add", 
            "--security-opt", "--pid", "--network", "--userns", "--uts", 
            "--ipc", "--device", "--entrypoint", "--privileged"
        };

        foreach (var flag in forbidden)
        {
            if (arguments.Contains(flag, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Security Policy Violation: Forbidden flag '{flag}' detected in tool arguments.");
            }
        }

        return arguments;
    }

    public async Task StopToolAsync(int scanId)
    {
        // Try to get process (Docker CLI)
        if (RunningProcesses.TryRemove(scanId, out var process))
        {
            try
            {
                if (!process.HasExited)
                {
                    process.Kill(true); // Kills the CLI, but container might still run? 
                    // Since we used --rm and attached mode, killing CLI *should* stop container if valid, but often it detaches.
                    // Better validation needed often, but for now strict kill.
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error killing docker cli process {scanId}: {ex.Message}");
            }
        }

        // Also explicitly stop the container using the ContainerId from DB
        using (var scope = _scopeFactory.CreateScope())
        {
             var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
             var scan = await context.ScanHistory.FindAsync(scanId);
             
             if (scan != null)
             {
                 scan.Status = ScanStatus.Stopped; // Mark as stopped
                 await context.SaveChangesAsync();

                 if (!string.IsNullOrEmpty(scan.ContainerId))
                 {
                     try
                     {
                         var stopInfo = new System.Diagnostics.ProcessStartInfo
                         {
                             FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
                             Arguments = $"stop {scan.ContainerId}",
                             CreateNoWindow = true,
                             UseShellExecute = false
                         };
                         System.Diagnostics.Process.Start(stopInfo);
                     }
                     catch (Exception ex)
                     {
                         Console.WriteLine($"Error stopping container {scan.ContainerId}: {ex.Message}");
                     }
                 }
             }

             await UpdateScanOutput(scanId, $"{Environment.NewLine}[!] PROCESS STOPPED BY USER.{Environment.NewLine}");
             await _hubContext.Clients.All.SendAsync("ScanOutput", new { ScanId = scanId, Output = $"{Environment.NewLine}[!] PROCESS STOPPED BY USER.{Environment.NewLine}" });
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

    public async Task HandleScanCompleteAsync(int scanId, int userId, string fullOutput)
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
                scan.RawOutput = fullOutput;
                await context.SaveChangesAsync();

                // Generate AI analysis
                var aiAnalysis = await aiService.AnalyzeScanOutputAsync(new AIAnalyzeDto
                {
                    RawOutput = fullOutput,
                    Tool = scan.Tool?.ToolName ?? "Unknown",
                    Target = scan.Target
                });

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

