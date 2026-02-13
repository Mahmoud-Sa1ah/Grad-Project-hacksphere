using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data.DTOs;
using PentestHub.API.Hubs;
using PentestHub.API.Data.Models;
using Microsoft.AspNetCore.SignalR;
using PentestHub.API.Repositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PentestHub.API.Services;

public class ToolService : IToolService
{
    private readonly IToolRepository _toolRepository;
    private readonly IHubContext<LauncherHub> _launcherHub;
    private readonly ILauncherService _launcherService;
    private readonly IDomainService _domainService;
    private readonly ILabRepository _labRepository;
    private readonly IUserRepository _userRepository;

    public ToolService(
        IToolRepository toolRepository, 
        IHubContext<LauncherHub> launcherHub, 
        ILauncherService launcherService,
        IDomainService domainService,
        ILabRepository labRepository,
        IUserRepository userRepository)
    {
        _toolRepository = toolRepository;
        _launcherHub = launcherHub;
        _launcherService = launcherService;
        _domainService = domainService;
        _labRepository = labRepository;
        _userRepository = userRepository;
    }

    public async Task<List<Tool>> GetAllToolsAsync()
    {
        var tools = await _toolRepository.GetAllAsync();
        return tools.ToList();
    }

    public async Task<Tool?> GetToolByIdAsync(int toolId)
    {
        return await _toolRepository.GetByIdAsync(toolId);
    }

    public async Task UploadToolPackageAsync(int toolId, byte[] packageData, string packageExtension)
    {
        var tool = await _toolRepository.GetByIdAsync(toolId);
        if (tool == null)
        {
            throw new Exception("Tool not found.");
        }

        tool.PackageData = packageData;
        tool.PackageExtension = packageExtension;
        await _toolRepository.UpdateAsync(tool);
        await _toolRepository.SaveChangesAsync();
    }

    public async Task<byte[]?> GetToolPackageDataAsync(int toolId)
    {
        return await _toolRepository.GetPackageDataAsync(toolId);
    }

    public async Task<ScanHistory> CreateScanAsync(int userId, ScanRequestDto scanRequest)
    {
        // Check for restrictions
        var tool = await _toolRepository.GetByIdAsync(scanRequest.ToolId);
        if (tool == null)
        {
            throw new Exception("Tool not found.");
        }

        // Failsafe: Ensure high-risk tools always require verification even if DB flag is missed
        var requiresVerification = tool.RequiresDomainVerification || 
                                   tool.ToolName.Equals("Nmap", StringComparison.OrdinalIgnoreCase) || 
                                   tool.ToolName.Equals("SQLMap", StringComparison.OrdinalIgnoreCase);

        if (requiresVerification)
        {
            var allowed = false;

            // 1. LAB TARGET AUTO-ALLOW: Only allow localhost/127.0.0.1 with correct port
            var activeLabs = await _labRepository.GetActiveLabInstancesAsync(userId);
            var targetStr = scanRequest.Target.ToLower().Trim();
            bool isLocal = targetStr.StartsWith("localhost") || targetStr.StartsWith("127.0.0.1");
            
            if (isLocal)
            {
                foreach (var lab in activeLabs)
                {
                    if (targetStr.Contains(lab.AssignedPort.ToString()))
                    {
                        allowed = true;
                        break;
                    }
                }
            }

            // 2. STATIC ALLOWED TARGETS (e.g. scanme.nmap.org)
            if (!allowed && !string.IsNullOrEmpty(tool.AllowedTargets))
            {
                var targets = tool.AllowedTargets.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(t => t.Trim().ToLower());
                if (targets.Any(t => targetStr.Contains(t)))
                {
                    allowed = true;
                }
            }

            // 3. DOMAIN VERIFICATION
            if (!allowed)
            {
                var isVerified = await _domainService.IsDomainVerifiedAsync(userId, scanRequest.Target);
                if (!isVerified)
                {
                    throw new UnauthorizedAccessException($"ACCESS DENIED: '{scanRequest.Target}' is not a verified domain or active lab. Please verify ownership in your Profile.");
                }
            }
        }

        var scan = new ScanHistory
        {
            UserId = userId,
            ToolId = scanRequest.ToolId,
            Target = scanRequest.Target,
            Arguments = scanRequest.Arguments,
            CreatedAt = DateTime.UtcNow
        };

        await _toolRepository.AddScanAsync(scan);
        await _toolRepository.SaveChangesAsync();

        // Launch tool
        await _launcherService.LaunchToolAsync(scan.ScanId, userId, tool.ToolName, "", (scanRequest.Arguments ?? "") + " " + scanRequest.Target);

        return scan;
    }

    public async Task<List<ScanHistory>> GetUserScansAsync(int userId)
    {
        var scans = await _toolRepository.GetUserScansAsync(userId);
        return scans.ToList();
    }

    public async Task<ScanHistory?> GetScanByIdAsync(int scanId, int userId)
    {
        return await _toolRepository.GetScanByIdAsync(scanId, userId);
    }

    public async Task<bool> DeleteScanAsync(int scanId, int userId)
    {
        var scan = await _toolRepository.GetScanByIdAsync(scanId, userId);
        if (scan == null)
            return false;

        try
        {
            await _toolRepository.StartTransactionAsync();
            
            var reports = await _toolRepository.GetReportsByScanIdAsync(scanId);
            foreach (var report in reports)
            {
                report.ScanId = null;
            }
            await _toolRepository.SaveChangesAsync();

            await _toolRepository.DeleteScanAsync(scan);
            await _toolRepository.SaveChangesAsync();
            
            await _toolRepository.CommitTransactionAsync();
            return true;
        }
        catch
        {
            await _toolRepository.RollbackTransactionAsync();
            throw;
        }
    }
}

