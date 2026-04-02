using PentestHub.API.Data.DTOs;
using PentestHub.API.Data.Models;

namespace PentestHub.API.Services;

public interface ISubscriptionService
{
    /// <summary>Gets the active subscription plan for a user. Returns Free plan if no subscription exists.</summary>
    Task<SubscriptionPlan> GetUserPlanAsync(int userId);

    /// <summary>Gets the active UserSubscription record for a user. Returns null if none.</summary>
    Task<UserSubscription?> GetUserSubscriptionAsync(int userId);

    /// <summary>All available plans.</summary>
    Task<List<SubscriptionPlan>> GetAllPlansAsync();

    /// <summary>Creates or upgrades the user's subscription to the given plan.</summary>
    Task<UpgradeResponseDto> UpgradeUserPlanAsync(int userId, int planId);

    /// <summary>Returns false if daily request count >= plan daily limit.</summary>
    Task<bool> CheckDailyLimitAsync(int userId, SubscriptionPlan plan, int todayCount);

    /// <summary>Returns false if monthly request count >= plan monthly limit.</summary>
    Task<bool> CheckMonthlyLimitAsync(int userId, SubscriptionPlan plan, int monthCount);

    /// <summary>Returns false if monthly token usage >= plan token budget.</summary>
    Task<bool> CheckTokenBudgetAsync(int userId, SubscriptionPlan plan, long monthTokens);

    /// <summary>Admin: forcibly set a user's plan.</summary>
    Task<bool> AdminSetUserPlanAsync(int userId, int planId, string? notes);

    /// <summary>Get plan by id.</summary>
    Task<SubscriptionPlan?> GetPlanByIdAsync(int planId);
}
