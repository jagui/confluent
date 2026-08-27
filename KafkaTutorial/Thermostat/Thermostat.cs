namespace Thermostat;

public record Thermostat(int Id, string Name)
{
    private const int MinValue = 15;
    private const int MaxValue = 35;

    public Reading RandomReading()
    {
        var temperature = Temperature.Celsius(Random.Shared.Next(MinValue, MaxValue));
        return new Reading(Id, Name, temperature.Degrees, DateTime.UtcNow);
    }
}