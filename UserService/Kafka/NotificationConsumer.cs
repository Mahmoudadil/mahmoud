using Confluent.Kafka;
using System.Text.Json;
using UserService.Database;
using UserService.DTOs.Notification;
using UserService.Models;
using UserService.Services.Abstraction;
using UserService.ViewModels;

namespace UserService.Kafka
{
    public class NotificationConsumer : BackgroundService
    {
        private readonly IConfiguration _config;
        private readonly IServiceScopeFactory _scopeFactory;

        public NotificationConsumer(IConfiguration config, IServiceScopeFactory scopeFactory)
        {
            _config = config;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumerConfig = new ConsumerConfig
            {
                BootstrapServers = _config["Kafka:BootstrapServers"],
                GroupId = _config["Kafka:ConsumerGroupId"], // Unique group ID for this service
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();

            consumer.Subscribe(new[] {
            _config["Kafka:Topics:StockReserved"],
            _config["Kafka:Topics:OutOfStock"]
        });

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(stoppingToken);
                    var topic = result.Topic;
                    var data = JsonSerializer.Deserialize<StockResponseVM>(result.Message.Value);

                    using var scope = _scopeFactory.CreateScope();
                    var notificationService =
                      scope.ServiceProvider.GetRequiredService<INotificationService>();

                    var notification = new CreateNotificationDto
                    {
                        OrderId = data.OrderId,
                        UserId = data.UserId,
                        Title = topic == _config["Kafka:Topics:StockReserved"]
                            ? "Order Confirmed"
                            : "Order Failed",
                        Message = topic == _config["Kafka:Topics:StockReserved"]
                                  ? $"Order #{data.OrderId} is confirmed!"
                                  : $"Order #{data.OrderId} failed: Out of stock.",
                    };

                    await notificationService.Send(notification);

                    Console.WriteLine($"[Notification Sent] Order {data.OrderId} status recorded.");
                }
                catch (ConsumeException ex)
                {
                    Console.WriteLine($"Kafka error: {ex.Error.Reason}");
                }
            }
            consumer.Close();
        }
    }
}
