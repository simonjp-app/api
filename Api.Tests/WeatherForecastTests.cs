namespace Api.Tests;

public class WeatherForecastTests
{
    [Theory]
    [InlineData(0, 32)]
    [InlineData(100, 211)]
    [InlineData(37, 98)]
    [InlineData(-20, -3)]
    public void TemperatureF_ConvertsFromCelsius(int celsius, int expectedFahrenheit)
    {
        var forecast = new WeatherForecast { TemperatureC = celsius };

        Assert.Equal(expectedFahrenheit, forecast.TemperatureF);
    }

    [Fact]
    public void Properties_CanBeSetAndRead()
    {
        var date = new DateOnly(2026, 1, 15);
        var forecast = new WeatherForecast
        {
            Date = date,
            TemperatureC = 25,
            Summary = "Warm"
        };

        Assert.Equal(date, forecast.Date);
        Assert.Equal(25, forecast.TemperatureC);
        Assert.Equal("Warm", forecast.Summary);
    }
}
