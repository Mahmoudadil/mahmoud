using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using OrderService.Database;
using OrderService.Enums;
using OrderService.ViewModels;
using System.Text.Json;

namespace OrderService.Kafka
{
    public class OrderResponseConsumer : BackgroundService
    {
        private readonly IConfiguration _config;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OrderResponseConsumer> _logger;

        public OrderResponseConsumer(IConfiguration config, IServiceScopeFactory scopeFactory, ILogger<OrderResponseConsumer> logger)
        {
            _config = config;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumerConfig = new ConsumerConfig
            {
                BootstrapServers = _config["Kafka:BootstrapServers"],
                GroupId = _config["Kafka:ConsumerGroupId"],
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(consumerConfig).Build();

            // Define topics from config
            var stockReservedTopic = _config["Kafka:Topics:StockReserved"];
            var outOfStockTopic = _config["Kafka:Topics:OutOfStock"];

            consumer.Subscribe(new[] { stockReservedTopic, outOfStockTopic });

            var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _logger.LogInformation("OrderResponseConsumer started. Listening for StockReserved and OutOfStock...");
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(stoppingToken);
                    if (string.IsNullOrEmpty(result?.Message?.Value)) continue;

                    var stockResponse = JsonSerializer.Deserialize<StockResponseVM>(result.Message.Value, jsonOptions);

                    if (stockResponse == null || stockResponse.OrderId == 0)
                    {
                        _logger.LogWarning("Received invalid message or OrderId is 0. Topic: {Topic}", result.Topic);
                        continue;
                    }

                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();

                    var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == stockResponse.OrderId, stoppingToken);

                    if (order == null)
                    {
                        _logger.LogError("Order {OrderId} not found in database.", stockResponse.OrderId);
                        continue;
                    }

                    if (result.Topic == stockReservedTopic)
                    {
                        order.OrderStatus = OrderStatus.Approved;
                        _logger.LogInformation("Setting Order {OrderId} to APPROVED.", order.Id);
                    }
                    else if (result.Topic == outOfStockTopic)
                    {
                        order.OrderStatus = OrderStatus.Cancelled;
                        _logger.LogInformation("Setting Order {OrderId} to CANCELLED.", order.Id);
                    }

                    await db.SaveChangesAsync(stoppingToken);
                }
                catch (ConsumeException ex)
                {
                    _logger.LogWarning("Kafka Error: {Reason}. Topic might not exist yet. Retrying...", ex.Error.Reason);
                    await Task.Delay(5000, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing order response.");
                }
            }

            consumer.Close();
        }
    }
}