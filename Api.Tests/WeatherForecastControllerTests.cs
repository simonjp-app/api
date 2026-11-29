using Api.Controllers;

namespace Api.Tests;

public class WeatherForecastControllerTests
{
    private static readonly string[] Summaries =
    [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    [Fact]
    public void Get_ReturnsFiveForecasts()
    {
        var forecasts = new WeatherForecastController().Get().ToArray();

        Assert.Equal(5, forecasts.Length);
    }

    [Fact]
    public void Get_ReturnsForecastsForTheNextFiveDays()
    {
        var before = DateOnly.FromDateTime(DateTime.Now);

        var forecasts = new WeatherForecastController().Get().ToArray();

        var after = DateOnly.FromDateTime(DateTime.Now);

        for (var i = 0; i < forecasts.Length; i++)
        {
            Assert.InRange(forecasts[i].Date, before.AddDays(i + 1), after.AddDays(i + 1));
        }
    }

    [Fact]
    public void Get_ReturnsTemperaturesWithinExpectedRange()
    {
        var forecasts = new WeatherForecastController().Get().ToArray();

        Assert.All(forecasts, forecast => Assert.InRange(forecast.TemperatureC, -20, 54));
    }

    [Fact]
    public void Get_ReturnsKnownSummaries()
    {
        var forecasts = new WeatherForecastController().Get().ToArray();

        Assert.All(forecasts, forecast => Assert.Contains(forecast.Summary, Summaries));
    }
}
