namespace TempConverter.Services
{
    public class TemperatureCalculator
    {
        public decimal CelsiusToFahrenheit(decimal celsius)
        {
            return (celsius * 9 / 5) + 32;
        }

        public decimal FahrenheitToCelsius(decimal fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }
    }
}