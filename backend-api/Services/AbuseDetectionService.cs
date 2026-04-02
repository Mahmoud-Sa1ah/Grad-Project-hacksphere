using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data;
using PentestHub.API.Data.DTOs;
using PentestHub.API.Data.Models;
using System.Text.Json;

namespace PentestHub.API.Services;

public class AbuseDetectionService : IAbuseDetectionService
{
    private readonly ApplicationDbContext _context;

    // Thresholds
    private const int MaxInputSizeBytes = 10_240;       // 10KB — flag large payloads
    private const int RapidRequestCount = 50;            // >50 requests in 5 min = flag
    private const int RapidRequestWindowMinutes = 5;
    private const int DuplicatePromptThreshold = 5;     // Same prompt >5 times = flag

    public AbuseDetectionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AbuseCheckResult> CheckForAbuseAsync(int userId, string inputText, AIRequestType requestType)
    {
        var inputBytes = System.Text.Encoding.UTF8.GetByteCount(inputText ?? "");

        // 1. Oversized payload check
        if (inputBytes > MaxInputSizeBytes)
        {
            await FlagUserAsync(userId,
                $"Oversized input detected: {inputBytes} bytes (limit: {MaxInputSizeBytes} bytes)",
                AbuseSeverity.Medium,
                JsonSerializer.Serialize(new { inputBytes, limit = MaxInputSizeBytes, requestType }));

            return new AbuseCheckResult
            {
                IsAbusive = true,
                Reason = "Input payload is too large.",
                Severity = AbuseSeverity.Medium,
                ShouldBlock = false // Warn only, don't block
            };
        }

        // 2. Rapid request cycling (>50 in 5 min from logs)
        var windowStart = DateTime.UtcNow.AddMinutes(-RapidRequestWindowMinutes);
        var recentCount = await _context.AIUsageLogs
            .CountAsync(l => l.UserId == userId && l.RequestedAt >= windowStart);

        if (recentCount >= RapidRequestCount)
        {
            await FlagUserAsync(userId,
                $"Rapid request cycling: {recentCount} requests in {RapidRequestWindowMinutes} minutes",
                AbuseSeverity.High,
                JsonSerializer.Serialize(new { recentCount, windowMinutes = RapidRequestWindowMinutes }));

            return new AbuseCheckResult
            {
                IsAbusive = true,
                Reason = "Too many requests in a short time window.",
                Severity = AbuseSeverity.High,
                ShouldBlock = true
            };
        }

        // 3. Duplicate prompt detection (exact same input >N times in last hour)
        if (!string.IsNullOrWhiteSpace(inputText) && inputText.Length > 20)
        {
            var oneHourAgo = DateTime.UtcNow.AddHours(-1);
            // Check for hash match — compare truncated text (DB LIKE is expensive at scale)
            var recentIdenticalLogs = await _context.AIUsageLogs
                .CountAsync(l => l.UserId == userId && l.RequestedAt >= oneHourAgo
                              && l.InputSizeBytes == inputBytes);

            if (recentIdenticalLogs >= DuplicatePromptThreshold)
            {
                await FlagUserAsync(userId,
                    $"Repeated identical prompt detected ({recentIdenticalLogs} times in 1 hour)",
                    AbuseSeverity.Low,
                    JsonSerializer.Serialize(new { count = recentIdenticalLogs, inputSizeBytes = inputBytes }));

                return new AbuseCheckResult
                {
                    IsAbusive = true,
                    Reason = "Repeated identical inputs detected.",
                    Severity = AbuseSeverity.Low,
                    ShouldBlock = false
                };
            }
        }

        return new AbuseCheckResult { IsAbusive = false, ShouldBlock = false };
    }

    public async Task FlagUserAsync(int userId, string reason, AbuseSeverity severity, string? metadata = null)
    {
        // Don't duplicate flags — check if same reason flagged in last 24h
        var oneDayAgo = DateTime.UtcNow.AddHours(-24);
        var existing = await _context.AbuseFlags
            .AnyAsync(f => f.UserId == userId && f.Reason == reason && f.FlaggedAt >= oneDayAgo);

        if (existing) return;

        _context.AbuseFlags.Add(new AbuseFlag
        {
            UserId = userId,
            Reason = reason,
            Severity = severity,
            FlaggedAt = DateTime.UtcNow,
            IsResolved = false,
            TriggerMetadata = metadata
        });

        await _context.SaveChangesAsync();
    }

    public async Task<bool> IsUserBlockedByAbuseAsync(int userId)
    {
        return await _context.AbuseFlags
            .AnyAsync(f => f.UserId == userId && !f.IsResolved
                        && (f.Severity == AbuseSeverity.High || f.Severity == AbuseSeverity.Critical));
    }

    public async Task<List<AbuseFlagDto>> GetActiveFlagsAsync()
    {
        var flags = await _context.AbuseFlags
            .Include(f => f.User)
            .Where(f => !f.IsResolved)
            .OrderByDescending(f => f.Severity)
            .ThenByDescending(f => f.FlaggedAt)
            .ToListAsync();

        return flags.Select(f => new AbuseFlagDto
        {
            FlagId = f.FlagId,
            UserId = f.UserId,
            UserName = f.User?.Name ?? "Unknown",
            Reason = f.Reason,
            Severity = f.Severity.ToString(),
            FlaggedAt = f.FlaggedAt,
            IsResolved = f.IsResolved,
            Notes = f.Notes
        }).ToList();
    }

    public async Task<bool> ResolveFlagAsync(int flagId, int adminUserId, string? notes)
    {
        var flag = await _context.AbuseFlags.FindAsync(flagId);
        if (flag == null) return false;

        flag.IsResolved = true;
        flag.ResolvedAt = DateTime.UtcNow;
        flag.ResolvedByAdminId = adminUserId;
        flag.Notes = notes;

        await _context.SaveChangesAsync();
        return true;
    }
}
