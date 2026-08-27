using System.Text.Json;
using Confluent.Kafka;
using Thermostat;


var config = new ConsumerConfig
{
    BootstrapServers = "localhost:9092",
    GroupId = "thermostat-readings-consumers",
    AutoOffsetReset = AutoOffsetReset.Earliest
};

var consumer = new ConsumerBuilder<int, string>(config).Build();
consumer.Subscribe(["thermostat_readings"]);
while (true)
{
    var consumeResult = consumer.Consume(CancellationToken.None);
    var reading = JsonSerializer.Deserialize<Reading>(consumeResult.Message.Value);
    Console.WriteLine(reading?.ToJson());
}