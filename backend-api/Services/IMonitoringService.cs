using PentestHub.API.Data.DTOs;
using PentestHub.API.Data.Models;

namespace PentestHub.API.Services;

public interface IMonitoringService
{
    /// <summary>Platform-wide metrics for admin dashboard.</summary>
    Task<MonitoringMetricsDto> GetSystemMetricsAsync();

    /// <summary>Per-user detailed breakdown for admin.</summary>
    Task<UserUsageAdminDto> GetUserMetricsAsync(int userId);

    /// <summary>All users usage list (for admin table).</summary>
    Task<List<UserUsageAdminDto>> GetAllUsersMetricsAsync(int page = 1, int pageSize = 50);

    /// <summary>How many users are on each plan.</summary>
    Task<Dictionary<string, int>> GetPlanDistributionAsync();

    /// <summary>Daily cost breakdown for last N days.</summary>
    Task<List<DailyCostDto>> GetDailyCostBreakdownAsync(int days = 30);
}

public class DailyCostDto
{
    public DateOnly Date { get; set; }
    public decimal TotalCost { get; set; }
    public int TotalRequests { get; set; }
    public long TotalTokens { get; set; }
}
