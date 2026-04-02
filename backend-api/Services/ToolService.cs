using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data.DTOs;
using PentestHub.API.Hubs;
using PentestHub.API.Data.Models;
using Microsoft.AspNetCore.SignalR;
using PentestHub.API.Repositories;
using PentestHub.API.Data;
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
    private readonly IScopeValidationService _scopeValidation;
    private readonly ApplicationDbContext _context;

    // Hardcoded list of tools that are COMPLETELY REMOVED from the platform
    private static readonly HashSet<string> BannedTools = new(StringComparer.OrdinalIgnoreCase)
    {
        "masscan", "gobuster", "dirsearch", "feroxbuster", "nikto",
        "ghauri", "xsstrike", "assetfinder", "hydra", "hashcat",
        "trufflehog", "bandit", "retire.js", "clair", "docker-bench",
        "kube-bench", "kube-hunter", "metasploit", "cobalt strike",
        "empire", "mimikatz", "responder", "bettercap", "ettercap"
    };

    public ToolService(
        IToolRepository toolRepository,
        IHubContext<LauncherHub> launcherHub,
        ILauncherService launcherService,
        IDomainService domainService,
        ILabRepository labRepository,
        IUserRepository userRepository,
        IScopeValidationService scopeValidation,
        ApplicationDbContext context)
    {
        _toolRepository = toolRepository;
        _launcherHub = launcherHub;
        _launcherService = launcherService;
        _domainService = domainService;
        _labRepository = labRepository;
        _userRepository = userRepository;
        _scopeValidation = scopeValidation;
        _context = context;
    }

    public async Task<List<Tool>> GetAllToolsAsync()
    {
        var tools = await _toolRepository.GetAllAsync();
        // Filter out banned tools from API responses
        return tools.Where(t => !BannedTools.Contains(t.ToolName)).ToList();
    }

    public async Task<Tool?> GetToolByIdAsync(int toolId)
    {
        var tool = await _toolRepository.GetByIdAsync(toolId);
        if (tool != null && BannedTools.Contains(tool.ToolName))
            return null; // Banned tool, pretend it doesn't exist
        return tool;
    }



    public async Task<ScanHistory> CreateScanAsync(int userId, ScanRequestDto scanRequest)
    {
        // ── STEP 0: Global Kill Switch ──
        var killSwitch = await _context.Set<SystemSettings>()
            .FirstOrDefaultAsync(s => s.Key == SystemSettings.Keys.DisableAllScans);
        if (killSwitch != null && killSwitch.Value.Equals("true", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("PLATFORM LOCKDOWN: All scans are temporarily disabled by administrator.");
        }

        // ── STEP 1: Tool validation ──
        var tool = await _toolRepository.GetByIdAsync(scanRequest.ToolId);
        if (tool == null)
            throw new Exception("Tool not found.");

        if (BannedTools.Contains(tool.ToolName))
            throw new UnauthorizedAccessException($"SECURITY: Tool '{tool.ToolName}' has been permanently removed from the platform.");

        // ── STEP 2: Per-User Rate Limiting ──
        await EnforceRateLimitsAsync(userId);

        // ── STEP 3: Scope Validation (DNS rebinding, IP blocking, lab/verified check) ──
        var scanMode = scanRequest.ScanMode ?? "Safe";
        var toolTargetType = SecureArgumentMapper.GetTargetType(tool.ToolName);

        // File/Data/Container tools don't need domain scope validation
        var requiresScopeValidation = toolTargetType != null
            && toolTargetType != "File"
            && toolTargetType != "Data"
            && toolTargetType != "Container";

        ScopeValidationResult? scopeResult = null;
        if (requiresScopeValidation)
        {
            scopeResult = await _scopeValidation.ValidateTargetAsync(userId, scanRequest.Target, scanMode);
        }

        // ── STEP 4: Verified Mode requires domain verification ──
        if (scanMode.Equals("Verified", StringComparison.OrdinalIgnoreCase) && requiresScopeValidation)
        {
            if (scopeResult?.TargetType != "Lab" && scopeResult?.TargetType != "Verified")
            {
                throw new UnauthorizedAccessException("SCOPE DENIED: Verified Mode requires a verified domain or active lab target.");
            }
        }

        // ── STEP 5: Secure Argument Mapping (NO raw CLI input) ──
        var safeArguments = SecureArgumentMapper.GetArguments(tool.ToolName, scanMode, scanRequest.ScanProfile);

        // ── STEP 6: Resolve docker image ──
        var dockerImage = SecureArgumentMapper.GetDockerImage(tool.ToolName);
        if (string.IsNullOrEmpty(dockerImage))
            throw new InvalidOperationException($"SECURITY: No Docker image registered for tool '{tool.ToolName}'.");

        // ── STEP 7: Create scan record with immutable snapshot ──
        var scan = new ScanHistory
        {
            UserId = userId,
            ToolId = scanRequest.ToolId,
            Target = scanRequest.Target,
            Arguments = safeArguments,
            CreatedAt = DateTime.UtcNow,
            ScanMode = scanMode,
            ArgumentsProfile = scanRequest.ScanProfile ?? "Default",
            ResolvedIP = scopeResult?.ResolvedIP,
        };

        await _toolRepository.AddScanAsync(scan);
        await _toolRepository.SaveChangesAsync();

        // ── STEP 8: Write Audit Log ──
        var audit = new AuditLog
        {
            UserId = userId,
            ToolId = scanRequest.ToolId,
            Target = scanRequest.Target,
            Mode = scanMode,
            ResolvedIP = scopeResult?.ResolvedIP,
            ArgumentsProfile = scanRequest.ScanProfile ?? "Default",
            Status = "Launched",
            Timestamp = DateTime.UtcNow
        };
        _context.Set<AuditLog>().Add(audit);
        await _context.SaveChangesAsync();

        // ── STEP 9: Launch tool in Docker container ──
        var targetFlag = SecureArgumentMapper.GetTargetFlag(tool.ToolName) ?? "";
        var isDnsTool = toolTargetType == "DNS";
        var isNetworkTool = toolTargetType == "Network";

        // Strip http:// or https:// for DNS and Network tools
        var sanitizedTarget = scanRequest.Target;
        if ((isDnsTool || isNetworkTool) && Uri.TryCreate(sanitizedTarget, UriKind.Absolute, out var uri))
        {
            sanitizedTarget = uri.Host;
        }

        // ── FIX: Lab Target Rewrite ──
        // When scope validation detects an active lab, it rewrites the target to the
        // Docker network alias ("targetlab") in SanitizedTarget. We MUST use that
        // rewritten target for ALL tool types, otherwise the tool hits localhost (itself).
        string effectiveTarget;
        if (scopeResult?.TargetType == "Lab")
        {
            // Lab: always use the scope-rewritten target (contains "targetlab" alias)
            effectiveTarget = scopeResult.SanitizedTarget;
            // Strip scheme for DNS/Network tools even after rewrite
            if ((isDnsTool || isNetworkTool) && Uri.TryCreate(effectiveTarget, UriKind.Absolute, out var labUri))
            {
                effectiveTarget = labUri.Host;
            }
        }
        else if (string.IsNullOrEmpty(targetFlag) && !isDnsTool)
        {
            // Non-lab positional (non-DNS): use resolved IP for DNS rebinding prevention
            effectiveTarget = scopeResult?.ResolvedIP ?? sanitizedTarget;
        }
        else
        {
            // URL flag or DNS tool: keep original (but sanitized) target
            effectiveTarget = sanitizedTarget;
        }

        // Build full argument string
        var fullArguments = string.IsNullOrEmpty(targetFlag)
            ? $"{safeArguments} {effectiveTarget}"
            : $"{safeArguments} {targetFlag} {effectiveTarget}";

        // ── FIX: Port for positional tools scanning labs ──
        // Nmap and similar positional tools lose the lab's port. Append -p {port}
        // so the tool scans the correct container port inside the Docker network.
        if (scopeResult?.TargetType == "Lab" && string.IsNullOrEmpty(targetFlag)
            && scopeResult.MatchedLabPort > 0 && isNetworkTool)
        {
            fullArguments += $" -p {scopeResult.MatchedLabPort}";
        }

        await _launcherService.LaunchToolAsync(scan.ScanId, userId, tool.ToolName, dockerImage, fullArguments, scopeResult?.DockerNetworkName);

        return scan;
    }

    // ═══════════════════════════════════════════════════════════
    // Rate Limiting
    // ═══════════════════════════════════════════════════════════
    private async Task EnforceRateLimitsAsync(int userId)
    {
        // Max concurrent scans (default 3)
        var maxConcurrentSetting = await _context.Set<SystemSettings>()
            .FirstOrDefaultAsync(s => s.Key == SystemSettings.Keys.MaxConcurrentScansPerUser);
        var maxConcurrent = int.TryParse(maxConcurrentSetting?.Value, out var mc) ? mc : 3;

        var runningScans = await _context.ScanHistory
            .CountAsync(s => s.UserId == userId && (s.Status == ScanStatus.Running || s.Status == ScanStatus.Pending));

        if (runningScans >= maxConcurrent)
            throw new InvalidOperationException($"RATE LIMIT: You already have {runningScans} active scans. Maximum allowed: {maxConcurrent}.");

        // Max scans per hour (default 20)
        var maxPerHourSetting = await _context.Set<SystemSettings>()
            .FirstOrDefaultAsync(s => s.Key == SystemSettings.Keys.MaxScansPerHourPerUser);
        var maxPerHour = int.TryParse(maxPerHourSetting?.Value, out var mph) ? mph : 20;

        var oneHourAgo = DateTime.UtcNow.AddHours(-1);
        var recentScans = await _context.ScanHistory
            .CountAsync(s => s.UserId == userId && s.CreatedAt >= oneHourAgo);

        if (recentScans >= maxPerHour)
            throw new InvalidOperationException($"RATE LIMIT: You have reached {maxPerHour} scans in the last hour. Please wait.");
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

    public async Task<Tool?> GetToolBySlugAsync(string slug)
    {
        var tool = await _toolRepository.GetBySlugAsync(slug);
        if (tool != null && BannedTools.Contains(tool.ToolName))
            return null;
        return tool;
    }
}
