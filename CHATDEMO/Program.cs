using Altromeda.Styli.Application.Protos;
using Grpc.Core;
using Grpc.Net.Client;

namespace CHATDEMO
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.Title = "gRPC Chat Client";

            var recipientId = 16;

            Console.Write("Enter JWT token (or leave empty): ");
            var token =
                "eyJhbGciOiJodHRwOi8vd3d3LnczLm9yZy8yMDAxLzA0L3htbGRzaWctbW9yZSNobWFjLXNoYTI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1laWRlbnRpZmllciI6IjExIiwiTmFtZSI6IkFMQVJBTSIsInJvbGUiOiJDdXN0b21lciIsIlByb2ZpbGVJZCI6IjgiLCJleHAiOjE3NzMyNTMzNTcsImlzcyI6IlN0eWxpIEFkbWlucyIsImF1ZCI6IlN0eWxpIFVzZXJzIn0.QSJVRInwpe6QUyEK9nA4WgzsUzltaecoLjHIEOug6b4";

            var channel = GrpcChannel.ForAddress("https://styli.runasp.net");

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
