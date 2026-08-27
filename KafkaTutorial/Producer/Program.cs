using Confluent.Kafka;


var config = new ProducerConfig
{
    BootstrapServers = "localhost:9092",
    Acks = Acks.All
};

var thermostats = new List<Thermostat.Thermostat>
{
    new(Random.Shared.Next(), "kitchen"),
    new(Random.Shared.Next(), "room")
};

using var producer = new ProducerBuilder<int, string>(config).Build();
foreach (var thermostat in thermostats)
{
    var reading = thermostat.RandomReading();
    var message = new Message<int, string>
    {
        Key = thermostat.Id,
        Timestamp = new Timestamp(reading.Timestamp),
        Value = reading.ToJson()
    };

    await producer.ProduceAsync("thermostat_readings", message);
}