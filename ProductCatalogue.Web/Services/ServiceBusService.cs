using Azure.Messaging.ServiceBus;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace ProductCatalogue.Web.Services
{
    public class ServiceBusService
    {
        private readonly string _connectionString;
        private readonly string _queueName;

        public ServiceBusService(IConfiguration configuration)
        {
            _connectionString = configuration["Azure:ServiceBus:ConnectionString"];
            _queueName = configuration["Azure:ServiceBus:QueueName"];
        }

        /// <summary>
        /// Sends a message to the configured Azure Service Bus queue.
        /// </summary>
        public async Task SendMessageAsync<T>(T message)
        {
            // Create client and sender
            await using var client = new ServiceBusClient(_connectionString);
            ServiceBusSender sender = client.CreateSender(_queueName);

            // Serialize message to JSON
            string body = JsonSerializer.Serialize(message, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            });

            // Create the Service Bus message
            ServiceBusMessage sbMessage = new ServiceBusMessage(body)
            {
                ContentType = "application/json",
                Subject = typeof(T).Name // Example: "OrderCreated"
            };

            // Send the message to the queue
            await sender.SendMessageAsync(sbMessage);

            // Optionally, you can log or output something here
            // e.g., Console.WriteLine($"Message sent to queue {_queueName}");
        }
    }
}
