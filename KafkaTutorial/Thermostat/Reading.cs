using System.Text.Json;

namespace Thermostat;

public record Reading(int Id, string Name, int Degrees, DateTime Timestamp)
{
    public string ToJson() => JsonSerializer.Serialize(this);
}