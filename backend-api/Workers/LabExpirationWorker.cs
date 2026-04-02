using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data;
using PentestHub.API.Data.Models;
using PentestHub.API.Services;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace PentestHub.API.Workers;

public class LabExpirationWorker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<LabExpirationWorker> _logger;

    public LabExpirationWorker(IServiceProvider serviceProvider, ILogger<LabExpirationWorker> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Lab Expiration Worker starting.");

        // ── STARTUP RECONCILIATION ──
        // On startup, check for orphaned lab instances where the Docker container
        // no longer exists (e.g. server crashed, Docker restarted).
        await ReconcileOrphanedLabsAsync();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DoWorkAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred executing Lab Expiration cleanup.");
            }

            // Runs every 60 seconds
            await Task.Delay(TimeSpan.FromSeconds(60), stoppingToken);
        }

        _logger.LogInformation("Lab Expiration Worker stopping.");
    }

    /// <summary>
    /// Startup reconciliation: finds all "active" lab instances in the database
    /// and verifies their Docker containers still exist. Marks orphaned ones as inactive.
    /// </summary>
    private async Task ReconcileOrphanedLabsAsync()
    {
        try
        {
            _logger.LogInformation("Running startup reconciliation for orphaned lab instances...");

            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var activeLabs = await context.ActiveLabInstances
                .Where(l => l.IsActive)
                .ToListAsync();

            if (activeLabs.Count == 0)
            {
                _logger.LogInformation("No active lab instances found. Reconciliation complete.");
                return;
            }

            _logger.LogInformation($"Found {activeLabs.Count} active lab instance(s). Checking Docker containers...");
            int orphanedCount = 0;

            foreach (var lab in activeLabs)
            {
                try
                {
                    var containerExists = await CheckContainerExistsAsync(lab.ContainerId);
                    if (!containerExists)
                    {
                        _logger.LogWarning($"Orphaned lab detected: UserId={lab.UserId}, LabId={lab.LabId}, Container={lab.ContainerId}. Marking inactive.");
                        lab.IsActive = false;
                        orphanedCount++;

                        // Also try to clean up the network (best effort)
                        if (!string.IsNullOrEmpty(lab.DockerNetworkName))
                        {
                            await RemoveNetworkAsync(lab.DockerNetworkName);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, $"Failed to check container {lab.ContainerId}, marking as inactive.");
                    lab.IsActive = false;
                    orphanedCount++;
                }
            }

            if (orphanedCount > 0)
            {
                await context.SaveChangesAsync();
                _logger.LogInformation($"Reconciliation complete: marked {orphanedCount} orphaned lab(s) as inactive.");
            }
            else
            {
                _logger.LogInformation("Reconciliation complete: all active labs have running containers.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Startup reconciliation failed. Will continue with normal operation.");
        }
    }

    private async Task DoWorkAsync(CancellationToken stoppingToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var labService = scope.ServiceProvider.GetRequiredService<ILabService>();

        // Find all labs that are past their expiration and still marked active
        var expiredLabs = context.Set<ActiveLabInstance>()
            .Where(l => l.IsActive && l.Expiration <= DateTime.UtcNow)
            .ToList();

        if (expiredLabs.Count > 0)
        {
            _logger.LogInformation($"Found {expiredLabs.Count} expired lab(s). Cleaning up...");

            foreach (var lab in expiredLabs)
            {
                try
                {
                    _logger.LogInformation($"Stopping expired lab: UserId={lab.UserId}, LabId={lab.LabId}, Alias={lab.ContainerAlias}");

                    // The StopLabSessionAsync method in LabService will handle docker rm, network rm, and DB updates
                    await labService.StopLabSessionAsync(lab.UserId, lab.LabId);
                }
                catch (Exception stopEx)
                {
                    _logger.LogError(stopEx, $"Failed to stop lab session User={lab.UserId}, Lab={lab.LabId}");
                }
            }
        }
    }

    /// <summary>
    /// Checks if a Docker container exists and is running.
    /// </summary>
    private static async Task<bool> CheckContainerExistsAsync(string containerId)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
                Arguments = $"inspect --format=\"{{{{.State.Running}}}}\" {containerId}",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var proc = System.Diagnostics.Process.Start(psi);
            if (proc != null)
            {
                var output = await proc.StandardOutput.ReadToEndAsync();
                await proc.WaitForExitAsync();
                return proc.ExitCode == 0 && output.Trim().Contains("true", StringComparison.OrdinalIgnoreCase);
            }
        }
        catch { /* Container doesn't exist */ }

        return false;
    }

    /// <summary>
    /// Best-effort removal of an orphaned Docker network.
    /// </summary>
    private static async Task RemoveNetworkAsync(string networkName)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = @"C:\Program Files\Docker\Docker\resources\bin\docker.exe",
                Arguments = $"network rm {networkName}",
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var proc = System.Diagnostics.Process.Start(psi);
            if (proc != null) await proc.WaitForExitAsync();
        }
        catch { /* Best effort */ }
    }
}
