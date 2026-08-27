using System.Text.Json;
using Confluent.Kafka;
using Thermostat;


var config = new ConsumerConfig
{
    BootstrapServers = "localhost:9092",
    GroupId = "thermostat-readings-consumers",
    AutoOffsetReset = AutoOffsetReset.Earliest
};

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var consumer = new ConsumerBuilder<int, string>(config).Build();
consumer.Subscribe(["thermostat_readings"]);
try
{
    while (!cts.IsCancellationRequested)
    {
        var consumeResult = consumer.Consume(cts.Token);
        var reading = JsonSerializer.Deserialize<Reading>(consumeResult.Message.Value);
        Console.WriteLine($"{consumeResult.TopicPartition.Partition.Value}: {reading?.ToJson()}");
    }
}
catch (OperationCanceledException) { }
finally
{
    consumer.Close(); // sends LeaveGroup → immediate rebalance, no timeout
}