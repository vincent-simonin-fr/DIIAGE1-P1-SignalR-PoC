using Microsoft.AspNetCore.SignalR;
using Server.Endpoints.Extensions;
using Server.Hubs;

var builder = WebApplication.CreateSlimBuilder(args);

builder.WebHost.UseKestrel(options =>
{
    options.ConfigureHttpsDefaults(httpsOptions =>
    {
        httpsOptions.SslProtocols = System.Security.Authentication.SslProtocols.Tls12;
    });
});
builder.Services.AddSignalR();
builder.Services.AddEndpoints(typeof(Program).Assembly);

var app = builder.Build();

app.UseHttpsRedirection();

//app.MapPost(
//    "broadcast",
//    async (BroadcastRequest request, IHubContext<RealTimeHub, IRealTimeHub> context) =>
//    {
//        await context.Clients.All.ReceiveMessage(request.Message);
//        return Results.NoContent();
//    }
//);

app.MapEndpoints();

app.MapHub<RealTimeHub>("hub");

app.Run();

// public record BroadcastRequest(string Message);