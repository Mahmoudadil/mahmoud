using Confluent.Kafka;
using ProductService.Kafka;
using ProductService.Services.Abstraction;
using ProductService.ViewModels;
using System.Text.Json;

namespace ProductService.Messaging.Consumers;

public class OrderPlacedConsumer : BackgroundService
{
    private readonly IConfiguration _config;
    private readonly IServiceScopeFactory _scopeFactory;

    public OrderPlacedConsumer(IConfiguration config, IServiceScopeFactory scopeFactory)
    {
        _config = config;
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = _config["Kafka:BootstrapServers"],
            GroupId = _config["Kafka:ConsumerGroupId"],
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        using var consumer =
            new ConsumerBuilder<Ignore, string>(consumerConfig).Build();

        consumer.Subscribe(_config["Kafka:Topics:OrderPlaced"]);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = consumer.Consume(stoppingToken);

                if (string.IsNullOrEmpty(result?.Message?.Value))
                    continue;

                var orderData =
                    JsonSerializer.Deserialize<OrderEventVM>(result.Message.Value);

                if (orderData == null)
                    continue;

                using var scope = _scopeFactory.CreateScope();

                var productService =
                    scope.ServiceProvider.GetRequiredService<IProductServices>();

                var kafkaProducer =
                    scope.ServiceProvider.GetRequiredService<KafkaProducer>();

                bool success = await productService.ReduceQuantity(
                    orderData.ProductId,
                    orderData.Quantity);

                var response = new StockResponseVM
                {
                    OrderId = orderData.OrderId,
                    UserId = orderData.UserId
                };
                if (success)
                {
                    await kafkaProducer.PublishAsync(
                        _config["Kafka:Topics:StockReserved"],
                        JsonSerializer.Serialize(response));
                }
                else
                {
                    await kafkaProducer.PublishAsync(
                        _config["Kafka:Topics:OutOfStock"],
                        JsonSerializer.Serialize(response));
                }
            }
        }
        catch (ConsumeException ex)
        {
            Console.WriteLine($"Kafka error: {ex.Error.Reason}");
        }
        finally
        {
            consumer.Close();
        }
    }
}