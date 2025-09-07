using Microsoft.AspNetCore.SignalR;
using Server.Endpoints.Contracts;
using Server.Hubs;

namespace Server.Endpoints;

public record BroadcastRequest(string Message);

public class Broadcast : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("broadcast", Handler).WithTags("Broadcast");
    }

    private async Task<IResult> Handler(BroadcastRequest request, IHubContext<RealTimeHub, IRealTimeHub> context)
    {
        await context.Clients.All.Notify(request.Message);
        return Results.NoContent();
    }
}
