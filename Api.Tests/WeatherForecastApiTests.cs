using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.Tests;

public class WeatherForecastApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public WeatherForecastApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsOkWithFiveForecasts()
    {
        var response = await _client.GetAsync("/WeatherForecast");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var forecasts = await response.Content.ReadFromJsonAsync<WeatherForecastDto[]>();

        Assert.NotNull(forecasts);
        Assert.Equal(5, forecasts.Length);
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsForecastsWithConsistentTemperatures()
    {
        var forecasts = await _client.GetFromJsonAsync<WeatherForecastDto[]>("/WeatherForecast");

        Assert.NotNull(forecasts);
        Assert.All(forecasts, forecast =>
        {
            Assert.InRange(forecast.TemperatureC, -20, 54);
            Assert.Equal(32 + (int)(forecast.TemperatureC / 0.5556), forecast.TemperatureF);
        });
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsDatesInAscendingOrder()
    {
        var forecasts = await _client.GetFromJsonAsync<WeatherForecastDto[]>("/WeatherForecast");

        Assert.NotNull(forecasts);
        Assert.Equal(forecasts.OrderBy(forecast => forecast.Date), forecasts);
    }

    private sealed record WeatherForecastDto(DateOnly Date, int TemperatureC, int TemperatureF, string? Summary);
}
