using Confluent.Kafka;

namespace OrderService.Messaging.Producers
{
    public class KafkaProducer
    {
        private readonly IConfiguration _config;
        private readonly IProducer<Null, string> _producer;

        public KafkaProducer(IConfiguration config)
        {
            _config = config;

            var producerConfig = new ProducerConfig
            {
                BootstrapServers = _config["Kafka:BootstrapServers"]
            };

            _producer = new ProducerBuilder<Null, string>(producerConfig).Build();
        }

        public async Task PublishAsync(string topic, string message)
        {
            await _producer.ProduceAsync(topic,
                new Message<Null, string> { Value = message });
        }
    }
}