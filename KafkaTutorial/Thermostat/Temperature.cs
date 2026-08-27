namespace Thermostat;

public class Temperature
{
    public int Degrees { get; }

    private Temperature(int degrees)
    {
        Degrees = degrees;
    }

    public static Temperature Celsius(int celsius)
    {
        return new Temperature(celsius);
    }
}