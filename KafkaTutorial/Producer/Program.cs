using Confluent.Kafka;
using Thermostat;


var config = new ProducerConfig
{
    BootstrapServers = "localhost:9092",
    Acks = Acks.All
};

using var producer = new ProducerBuilder<int, string>(config).Build();

var thermostat = new Thermostat.Thermostat(42, "kitchen");
var reading = thermostat.RandomReading();
var message = new Message<int, string>
{
    Key = thermostat.Id,
    Timestamp = new Timestamp(reading.Timestamp),
    Value = reading.ToJson()
};

await producer.ProduceAsync("thermostat_readings", message);