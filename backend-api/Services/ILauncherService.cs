namespace PentestHub.API.Services;

public interface ILauncherService
{
    Task SendCommandAsync(int scanId, string toolName, string target, string arguments);
    Task LaunchToolAsync(int scanId, int userId, string toolName, string dockerImage, string arguments, string? dockerNetworkName = null);
    Task StopToolAsync(int scanId);
    Task<bool> IsLauncherConnectedAsync();
    Task UpdateScanOutput(int scanId, string output);
}
