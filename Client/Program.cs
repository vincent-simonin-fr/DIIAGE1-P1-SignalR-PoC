// See https://aka.ms/new-console-template for more information
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;

Console.WriteLine("Client démarré. Connexion au serveur...");

// new Action<Client.HttpConnectionOptions>(e =>
//      e.DefaultTransferFormat = Microsoft.AspNetCore.Connections.TransferFormat.Binary)
HubConnection connection = new HubConnectionBuilder()
    .WithUrl(
        "wss://localhost:7979/hub", 
        HttpTransportType.WebSockets)
    .WithAutomaticReconnect()
    .Build();

connection.On<string>("Notify", (message) =>
{
    Console.WriteLine($"Message reçu de {message}");
});

try
{
    await connection.StartAsync();
    Console.WriteLine("Connecté au hub SignalR.");
}
catch (Exception ex)
{
    Console.WriteLine($"Erreur de connexion : {ex.Message}");
    return;
}

// Boucle pour envoyer des messages
while (true)
{
    Console.WriteLine("Message à envoyer (Entrée ou 'exit' pour quitter) : ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Trim().ToLower() == "exit") break;

    await connection.SendAsync("SendMessage", input);
}

await connection.StopAsync();