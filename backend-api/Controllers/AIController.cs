using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PentestHub.API.Data.DTOs;
using PentestHub.API.Data.Models;
using PentestHub.API.Services;
using System.Security.Claims;
using System.Text.Json;

namespace PentestHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AIController : ControllerBase
{
    private readonly IAIService _aiService;
    private readonly IUsageTrackingService _usageTracking;
    private readonly ISubscriptionService _subscriptionService;

    public AIController(IAIService aiService, IUsageTrackingService usageTracking,
        ISubscriptionService subscriptionService)
    {
        _aiService = aiService;
        _usageTracking = usageTracking;
        _subscriptionService = subscriptionService;
    }

    [HttpPost("analyze")]
    public async Task<IActionResult> Analyze([FromBody] AIAnalyzeDto analyzeDto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var result = await _aiService.AnalyzeScanOutputAsync(analyzeDto, userId);
        return Ok(result);
    }

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var response = await _aiService.ChatAsync(dto, userId);
        return Ok(new { response });
    }

    /// <summary>
    /// Streams the AI chat response as Server-Sent Events (SSE).
    /// Each chunk arrives as:  data: {"chunk":"...text..."}\n\n
    /// Stream ends with:       data: [DONE]\n\n
    /// </summary>
    [HttpPost("chat/stream")]
    public async Task ChatStream([FromBody] ChatDto dto, CancellationToken ct)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        Response.Headers["Content-Type"] = "text/event-stream; charset=utf-8";
        Response.Headers["Cache-Control"] = "no-cache, no-store";
        Response.Headers["X-Accel-Buffering"] = "no";   // disable nginx buffering
        Response.Headers["Connection"] = "keep-alive";

        await Response.Body.FlushAsync(ct);

        try
        {
            await foreach (var chunk in _aiService.ChatStreamAsync(dto, userId, ct))
            {
                if (ct.IsCancellationRequested) break;

                // Escape the chunk for JSON — use JsonSerializer for safety
                var payload = JsonSerializer.Serialize(new { chunk });
                var line = $"data: {payload}\n\n";
                var bytes = System.Text.Encoding.UTF8.GetBytes(line);
                await Response.Body.WriteAsync(bytes, ct);
                await Response.Body.FlushAsync(ct);
            }

            // Send done sentinel
            if (!ct.IsCancellationRequested)
            {
                var done = System.Text.Encoding.UTF8.GetBytes("data: [DONE]\n\n");
                await Response.Body.WriteAsync(done, ct);
                await Response.Body.FlushAsync(ct);
            }
        }
        catch (OperationCanceledException) { /* client disconnected — normal */ }
    }


    /// <summary>
    /// Returns the current user's AI usage stats: requests used/limit, tokens, cost, plan info.
    /// </summary>
    [HttpGet("usage")]
    public async Task<IActionResult> GetMyUsage()
    {
        try
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var stats = await _usageTracking.GetUserUsageStatsAsync(userId);
            return Ok(stats);
        }
        catch (Exception)
        {
            // Tables may not exist yet (new deployment). Return a safe default so the widget doesn't show an error.
            return Ok(new UsageStatsDto
            {
                UserId = 0,
                PlanName = "Free",
                PriceMonthly = 0,
                DailyRequests = 0,
                DailyLimit = 50,
                DailyUsagePercent = 0,
                MonthlyRequests = 0,
                MonthlyLimit = 1000,
                MonthlyUsagePercent = 0,
                TokensToday = 0,
                TokensThisMonth = 0,
                MonthlyTokenBudget = 500000,
                CostToday = 0,
                CostThisMonth = 0,
                IsDailyLimitExceeded = false,
                IsMonthlyLimitExceeded = false,
                IsTokenBudgetExceeded = false,
                IsRateLimited = false,
                BillingCycleStart = DateTime.UtcNow,
                NextResetDate = DateTime.UtcNow.Date.AddDays(1)
            });
        }
    }

    /// <summary>
    /// Returns all available subscription plans (no auth required for display purposes).
    /// </summary>
    [HttpGet("plans")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPlans()
    {
        try
        {
            var userId = 0;
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdClaim, out userId);

            var plans = await _subscriptionService.GetAllPlansAsync();

            SubscriptionPlan? currentPlan = null;
            if (userId > 0)
                currentPlan = await _subscriptionService.GetUserPlanAsync(userId);

            var dtos = plans.Select(p =>
            {
                List<string> features = new();
                try { features = JsonSerializer.Deserialize<List<string>>(p.FeaturesJson) ?? new(); }
                catch { /* ignore */ }

                return new SubscriptionPlanDto
                {
                    PlanId = p.PlanId,
                    Name = p.Name,
                    DailyLimit = p.DailyRequestLimit,
                    MonthlyLimit = p.MonthlyRequestLimit,
                    RequestsPerMinute = p.RequestsPerMinute,
                    RequestsPerHour = p.RequestsPerHour,
                    MonthlyTokenBudget = p.MonthlyTokenBudget,
                    PriceMonthly = p.PriceMonthly,
                    Description = p.Description,
                    Features = features,
                    IsCurrentPlan = currentPlan?.PlanId == p.PlanId
                };
            }).ToList();

            return Ok(dtos);
        }
        catch (Exception)
        {
            // DB tables may not exist yet — return empty list so page still renders
            return Ok(new List<SubscriptionPlanDto>());
        }
    }

    /// <summary>
    /// Upgrades or changes the current user's subscription plan.
    /// </summary>
    [HttpPost("upgrade")]
    public async Task<IActionResult> Upgrade([FromBody] UpgradeRequestDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
        var result = await _subscriptionService.UpgradeUserPlanAsync(userId, dto.PlanId);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }
}
