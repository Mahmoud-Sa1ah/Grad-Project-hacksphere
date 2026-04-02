namespace PentestHub.API.Services;

public interface IDashboardService
{
    Task<object> GetDashboardDataAsync(int userId, string timeFilter);
}
