using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PentestHub.API.Data.DTOs;
using PentestHub.API.Services;
using System.Security.Claims;

namespace PentestHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class MonitoringController : ControllerBase
{
    private readonly IMonitoringService _monitoring;
    private readonly ISubscriptionService _subscriptionService;
    private readonly IAbuseDetectionService _abuseDetection;
    private readonly IRateLimitService _rateLimitService;

    public MonitoringController(IMonitoringService monitoring,
        ISubscriptionService subscriptionService,
        IAbuseDetectionService abuseDetection,
        IRateLimitService rateLimitService)
    {
        _monitoring = monitoring;
        _subscriptionService = subscriptionService;
        _abuseDetection = abuseDetection;
        _rateLimitService = rateLimitService;
    }

    /// <summary>Platform-wide metrics: totals, costs, active users, top consumers, plan distribution.</summary>
    [HttpGet("metrics")]
    public async Task<IActionResult> GetMetrics()
    {
        var metrics = await _monitoring.GetSystemMetricsAsync();
        return Ok(metrics);
    }

    /// <summary>Daily cost breakdown for the past N days.</summary>
    [HttpGet("costs")]
    public async Task<IActionResult> GetCosts([FromQuery] int days = 30)
    {
        var costs = await _monitoring.GetDailyCostBreakdownAsync(Math.Min(days, 365));
        return Ok(costs);
    }

    /// <summary>Plan distribution across all users.</summary>
    [HttpGet("plan-distribution")]
    public async Task<IActionResult> GetPlanDistribution()
    {
        var dist = await _monitoring.GetPlanDistributionAsync();
        return Ok(dist);
    }

    /// <summary>All users usage list (paginated).</summary>
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var users = await _monitoring.GetAllUsersMetricsAsync(page, Math.Min(pageSize, 100));
        return Ok(users);
    }

    /// <summary>Get detailed usage metrics for a specific user.</summary>
    [HttpGet("users/{userId}/usage")]
    public async Task<IActionResult> GetUserUsage(int userId)
    {
        try
        {
            var metrics = await _monitoring.GetUserMetricsAsync(userId);
            return Ok(metrics);
        }
        catch (Exception ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>Forcibly set a user's subscription plan (admin override).</summary>
    [HttpPost("users/{userId}/set-plan")]
    public async Task<IActionResult> SetUserPlan(int userId, [FromBody] SetUserPlanDto dto)
    {
        var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var success = await _subscriptionService.AdminSetUserPlanAsync(userId, dto.PlanId, dto.Notes);

        if (!success)
            return BadRequest(new { error = "Failed to set plan. Plan may not exist." });

        return Ok(new { success = true, message = $"Plan updated for user {userId}." });
    }

    /// <summary>Reset rate limits for a specific user (unblock from rate limiting).</summary>
    [HttpPost("users/{userId}/reset-rate-limits")]
    public async Task<IActionResult> ResetRateLimits(int userId)
    {
        await _rateLimitService.ResetUserRateLimitsAsync(userId);
        return Ok(new { success = true, message = $"Rate limits reset for user {userId}." });
    }

    /// <summary>Get all active (unresolved) abuse flags.</summary>
    [HttpGet("abuse-flags")]
    public async Task<IActionResult> GetAbuseFlags()
    {
        var flags = await _abuseDetection.GetActiveFlagsAsync();
        return Ok(flags);
    }

    /// <summary>Resolve an abuse flag and optionally add admin notes.</summary>
    [HttpPost("abuse-flags/{flagId}/resolve")]
    public async Task<IActionResult> ResolveFlag(int flagId, [FromBody] ResolveFlagDto dto)
    {
        var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var success = await _abuseDetection.ResolveFlagAsync(flagId, adminId, dto.Notes);

        if (!success)
            return NotFound(new { error = "Abuse flag not found." });

        return Ok(new { success = true, message = "Abuse flag resolved." });
    }
}
