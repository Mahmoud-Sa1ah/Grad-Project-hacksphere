using Microsoft.AspNetCore.SignalR;
using PentestHub.API.Services;
using Microsoft.AspNetCore.Authorization;

namespace PentestHub.API.Hubs;

[Authorize]
public class LauncherHub : Hub
{
    private readonly ILauncherService _launcherService;

    public LauncherHub(ILauncherService launcherService)
    {
        _launcherService = launcherService;
    }

    public override async Task OnConnectedAsync()
    {
        LauncherService.RegisterLauncher(Context.ConnectionId);
        await Clients.All.SendAsync("LauncherStatusChanged", new { IsOnline = true });
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        LauncherService.UnregisterLauncher(Context.ConnectionId);
        await Clients.All.SendAsync("LauncherStatusChanged", new { IsOnline = false });
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Join a scan-specific SignalR group to receive output only for this scan.
    /// </summary>
    public async Task JoinScanGroup(int scanId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"scan-{scanId}");
    }

    /// <summary>
    /// Leave a scan-specific SignalR group.
    /// </summary>
    public async Task LeaveScanGroup(int scanId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"scan-{scanId}");
    }

    public async Task SendOutput(int scanId, string output)
    {
        await _launcherService.UpdateScanOutput(scanId, output);
        await Clients.Group($"scan-{scanId}").SendAsync("ScanOutput", new { ScanId = scanId, Output = output });
    }

    public async Task ScanComplete(int scanId, int userId, string fullOutput)
    {
        if (_launcherService is LauncherService service)
        {
            await service.HandleScanCompleteAsync(scanId, userId, fullOutput);
        }
    }
}
