using Microsoft.AspNetCore.SignalR;

namespace Dispatch.Api.Hubs;

public class DispatchHub : Hub
{
    public async Task JoinDashboard()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "dispatch-dashboard");
    }
}
