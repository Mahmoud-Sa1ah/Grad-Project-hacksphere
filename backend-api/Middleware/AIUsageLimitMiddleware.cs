using PentestHub.API.Services;
using System.Security.Claims;
using System.Text.Json;

namespace PentestHub.API.Middleware;

/// <summary>
/// Middleware that enforces business-level usage limits (daily/monthly requests and token budget)
/// and blocks users flagged for abuse.
/// Must run AFTER AIRateLimitMiddleware.
/// Returns HTTP 402 Payment Required when plan limit is exceeded.
/// Returns HTTP 403 Forbidden for abuse-blocked users.
/// </summary>
public class AIUsageLimitMiddleware
{
    private readonly RequestDelegate _next;

    public AIUsageLimitMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ISubscriptionService subscriptionService,
        IUsageTrackingService usageTrackingService, IAbuseDetectionService abuseDetectionService)
    {
        // Only intercept /api/ai/* routes (except the usage/plans endpoints themselves)
        if (!context.Request.Path.StartsWithSegments("/api/ai", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        // Skip the informational endpoints (usage stats, plans, upgrade)
        var path = context.Request.Path.Value?.ToLower() ?? "";
        if (path.EndsWith("/usage") || path.EndsWith("/plans") || path.EndsWith("/upgrade"))
        {
            await _next(context);
            return;
        }

        // Must be authenticated
        if (!context.User.Identity?.IsAuthenticated ?? true)
        {
            await _next(context);
            return;
        }

        var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out int userId))
        {
            await _next(context);
            return;
        }

        // 1. Check abuse block FIRST
        var isAbused = await abuseDetectionService.IsUserBlockedByAbuseAsync(userId);
        if (isAbused)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                error = "account_restricted",
                message = "Your account has been flagged for suspicious activity. Please contact support.",
                supportUrl = "/support"
            }));
            return;
        }

        // 2. Get plan and current usage counts
        var plan = await subscriptionService.GetUserPlanAsync(userId);
        var todayCount = await usageTrackingService.GetTodayRequestCountAsync(userId);
        var monthCount = await usageTrackingService.GetMonthRequestCountAsync(userId);
        var monthTokens = await usageTrackingService.GetMonthTokenCountAsync(userId);

        // 3. Check daily limit
        var dailyOk = await subscriptionService.CheckDailyLimitAsync(userId, plan, todayCount);
        if (!dailyOk)
        {
            context.Response.StatusCode = StatusCodes.Status402PaymentRequired;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                error = "daily_limit_exceeded",
                message = $"You have used all {plan.DailyRequestLimit} of your daily AI requests on the {plan.Name} plan. Limit resets at midnight UTC.",
                limitType = "daily",
                currentUsage = todayCount,
                limit = plan.DailyRequestLimit,
                currentPlan = plan.Name,
                upgradeUrl = "/plans"
            }));
            return;
        }

        // 4. Check monthly limit
        var monthlyOk = await subscriptionService.CheckMonthlyLimitAsync(userId, plan, monthCount);
        if (!monthlyOk)
        {
            context.Response.StatusCode = StatusCodes.Status402PaymentRequired;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                error = "monthly_limit_exceeded",
                message = $"You have used all {plan.MonthlyRequestLimit} of your monthly AI requests on the {plan.Name} plan.",
                limitType = "monthly",
                currentUsage = monthCount,
                limit = plan.MonthlyRequestLimit,
                currentPlan = plan.Name,
                upgradeUrl = "/plans"
            }));
            return;
        }

        // 5. Check token budget
        var tokenOk = await subscriptionService.CheckTokenBudgetAsync(userId, plan, monthTokens);
        if (!tokenOk)
        {
            context.Response.StatusCode = StatusCodes.Status402PaymentRequired;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                error = "token_budget_exceeded",
                message = $"You have exhausted your monthly token budget of {plan.MonthlyTokenBudget:N0} tokens on the {plan.Name} plan.",
                limitType = "token_budget",
                currentUsage = monthTokens,
                limit = plan.MonthlyTokenBudget,
                currentPlan = plan.Name,
                upgradeUrl = "/plans"
            }));
            return;
        }

        await _next(context);
    }
}
