using Altromeda.Afiti.BLL.Grpc.Chats;
using Grpc.Core;
using Grpc.Net.Client;

namespace CHATDEMO
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.Title = "gRPC Chat Client";

            var recipientId = 133;

            Console.Write("Enter JWT token (or leave empty): ");
            var token =
                "eyJhbGciOiJodHRwOi8vd3d3LnczLm9yZy8yMDAxLzA0L3htbGRzaWctbW9yZSNobWFjLXNoYTI1NiIsInR5cCI6IkpXVCJ9.eyJVc2VySWQiOiI5OCIsIk5hbWUiOiJLYXJpbSBpcyBhIHB0aWVudCIsIlBob3RvVXJsIjoiaHR0cHM6Ly9yamR6dG15bGllb21mbnp3emlyaS5zdXBhYmFzZS5jby9zdG9yYWdlL3YxL29iamVjdC9wdWJsaWMvYWZpdGkvOTgvcGhvdG8vLmpwZy9hNWE3YzViNi0xNDQ5LTQzZjQtODZhOC1lMzEzOTY4NDA5OTAuanBnIiwiUGhvbmUiOiIrOTY0NzgzMDAwMDAwMCIsInJvbGUiOiJQYXRpZW50IiwiUHJvZmlsZUlkIjoiNDYiLCJleHAiOjE3NjM5MjY4ODYsImlzcyI6IkFmaXRpIEFkbWlucyIsImF1ZCI6IkFmaXRpIFVzZXJzIn0.1EhYP-cs2WPryKJZdwuSYo9Uu8TyIq3JSyBwkUm95_w";

            var channel = GrpcChannel.ForAddress("https://afiti.runasp.net");

            var client = new GrpcChatService.GrpcChatServiceClient(channel);

            var headers = new Metadata { { "Authorization", $"Bearer {token}" } };

            using var call = client.SendMessage(headers: headers);

            var readTask = Task.Run(async () =>
            {
                await foreach (var message in call.ResponseStream.ReadAllAsync())
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\nMessage from {message.CreatorId}: {message.Content}");
                    Console.ResetColor();
                    Console.Write("> ");
                }
            });

            Console.WriteLine("Start chatting! Type 'exit' to quit.");
            while (true)
            {
                var text = Console.ReadLine();

                if (string.Equals(text, "exit", StringComparison.OrdinalIgnoreCase))
                    break;

                var msg = new GrpcSendMessageRequest
                {
                    RecipientId = recipientId,
                    Message = text,
                    Type = GrpcMessageType.Text,
                    MediaUrl = string.Empty,
                };
                await call.RequestStream.WriteAsync(msg);
            }

            await call.RequestStream.CompleteAsync();
            await readTask;

            Console.WriteLine("Disconnected.");
        }
    }
}
