using Microsoft.AspNetCore.SignalR;

namespace Server.Hubs;

public interface IRealTimeHub
{
    Task Notify(string message);
}

public sealed class RealTimeHub : Hub<IRealTimeHub>
{
    public override async Task OnConnectedAsync()
    {
        await Clients.All.Notify($"New member {Context.ConnectionId} joined");
    }

    public async Task SendMessage(string message)
    {
        await Clients.AllExcept([Context.ConnectionId]).Notify($"{Context.ConnectionId}: {message}");
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);

        await Clients.All.Notify($"{Context.ConnectionId} disconnected");
    }
}
