using Microsoft.EntityFrameworkCore;
using PentestHub.API.Data;
using PentestHub.API.Data.DTOs;
using PentestHub.API.Data.Models;
using System.Text.Json;

namespace PentestHub.API.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly ApplicationDbContext _context;
    private const int FreePlanId = 1;

    public SubscriptionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SubscriptionPlan> GetUserPlanAsync(int userId)
    {
        var sub = await _context.UserSubscriptions
            .Include(s => s.Plan)
            .Where(s => s.UserId == userId && s.IsActive)
            .OrderByDescending(s => s.StartDate)
            .FirstOrDefaultAsync();

        if (sub?.Plan != null)
            return sub.Plan;

        // Default to Free plan
        var freePlan = await _context.SubscriptionPlans.FindAsync(FreePlanId);
        return freePlan ?? throw new InvalidOperationException("Free plan not found in database. Run migrations.");
    }

    public async Task<UserSubscription?> GetUserSubscriptionAsync(int userId)
    {
        return await _context.UserSubscriptions
            .Include(s => s.Plan)
            .Where(s => s.UserId == userId && s.IsActive)
            .OrderByDescending(s => s.StartDate)
            .FirstOrDefaultAsync();
    }

    public async Task<List<SubscriptionPlan>> GetAllPlansAsync()
    {
        return await _context.SubscriptionPlans
            .Where(p => p.IsActive)
            .OrderBy(p => p.PriceMonthly)
            .ToListAsync();
    }

    public async Task<SubscriptionPlan?> GetPlanByIdAsync(int planId)
    {
        return await _context.SubscriptionPlans.FindAsync(planId);
    }

    public async Task<UpgradeResponseDto> UpgradeUserPlanAsync(int userId, int planId)
    {
        var plan = await _context.SubscriptionPlans.FindAsync(planId);
        if (plan == null || !plan.IsActive)
            return new UpgradeResponseDto { Success = false, Message = "Plan not found or inactive." };

        // Deactivate any existing subscription
        var existing = await _context.UserSubscriptions
            .Where(s => s.UserId == userId && s.IsActive)
            .ToListAsync();

        foreach (var s in existing)
        {
            s.IsActive = false;
            s.EndDate = DateTime.UtcNow;
            s.UpdatedAt = DateTime.UtcNow;
        }

        // Create new subscription
        var newSub = new UserSubscription
        {
            UserId = userId,
            PlanId = planId,
            StartDate = DateTime.UtcNow,
            BillingCycleStart = DateTime.UtcNow,
            IsActive = true,
            PaymentStatus = planId == FreePlanId ? "Free" : "Active",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.UserSubscriptions.Add(newSub);
        await _context.SaveChangesAsync();

        return new UpgradeResponseDto
        {
            Success = true,
            Message = $"Successfully upgraded to {plan.Name} plan.",
            PlanName = plan.Name
        };
    }

    public bool CheckLimit(int current, int limit)
    {
        if (limit == -1) return true;  // -1 = unlimited
        return current < limit;
    }

    public Task<bool> CheckDailyLimitAsync(int userId, SubscriptionPlan plan, int todayCount)
    {
        return Task.FromResult(CheckLimit(todayCount, plan.DailyRequestLimit));
    }

    public Task<bool> CheckMonthlyLimitAsync(int userId, SubscriptionPlan plan, int monthCount)
    {
        return Task.FromResult(CheckLimit(monthCount, plan.MonthlyRequestLimit));
    }

    public Task<bool> CheckTokenBudgetAsync(int userId, SubscriptionPlan plan, long monthTokens)
    {
        if (plan.MonthlyTokenBudget == -1) return Task.FromResult(true);
        return Task.FromResult(monthTokens < plan.MonthlyTokenBudget);
    }

    public async Task<bool> AdminSetUserPlanAsync(int userId, int planId, string? notes)
    {
        var result = await UpgradeUserPlanAsync(userId, planId);
        return result.Success;
    }
}
