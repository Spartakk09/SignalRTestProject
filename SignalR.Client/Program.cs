using Microsoft.AspNetCore.SignalR.Client;

namespace SignalRTestClient;

public class Program
{
    static async Task Main(string[] args)
    {
        Console.Title = "SignalR Console Chat";

        Console.WriteLine("=== Console Chat Client ===");
        Console.Write("Enter your username: ");
        
        var user = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(user))
        {
            Console.WriteLine("Username cannot be empty. Exiting...");
            return;
        }

        var connection = new HubConnectionBuilder()
            .WithUrl("https://localhost:7188/chathub")
            .WithAutomaticReconnect()
            .Build();

        connection.On<string, string>("ReceiveMessage", (sender, message) =>
        {
            // Prevent own messages from double printing
            if (!string.Equals(sender, user, StringComparison.OrdinalIgnoreCase))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n{sender}: {message}");
                Console.ResetColor();
                Console.Write("> ");
            }
        });

        connection.On<string>("RequestUsername", (msg) =>
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[Server Request] {msg}");
            Console.ResetColor();
        });


        Console.WriteLine("\nConnecting to chat server...");
        await connection.StartAsync();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Connected! Type messages and press Enter to send. Type '/exit' to quit.");
        Console.ResetColor();

        while (true)
        {
            Console.Write("> ");
            var message = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(message))
                continue;

            if (message.Equals("/exit", StringComparison.OrdinalIgnoreCase))
                break;

            try
            {
                await connection.SendAsync("SendMessage", user, message);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error sending message: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}
