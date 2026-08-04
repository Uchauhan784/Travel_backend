using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Model;

namespace TravelMate.INTEGRATIONSERVICES.Weather;

/// <summary>
/// Open-Meteo weather provider implementation (Free, no API key required).
/// </summary>
public sealed class OpenWeatherProvider(HttpClient httpClient, IConfiguration configuration, ILogger<OpenWeatherProvider> logger) : IWeatherProvider
{
    /// <inheritdoc />
    public async Task<WeatherDto> GetWeatherAsync(string location, CancellationToken cancellationToken)
    {
        try
        {
            var geocodingUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(location)}&count=1&language=en&format=json";
            using var geoResponse = await httpClient.GetAsync(geocodingUrl, cancellationToken).ConfigureAwait(false);

            if (!geoResponse.IsSuccessStatusCode)
            {
                return new WeatherDto(location, 0, $"Geocoding lookup failed for {location}.");
            }

            var geoString = await geoResponse.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            using var geoDocument = JsonDocument.Parse(geoString);

            if (!geoDocument.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
            {
                return new WeatherDto(location, 0, $"Location '{location}' not found.");
            }

            var firstResult = results[0];
            var lat = firstResult.GetProperty("latitude").GetDouble();
            var lon = firstResult.GetProperty("longitude").GetDouble();
            var matchedName = firstResult.GetProperty("name").GetString() ?? location;

            var weatherUrl = $"v1/forecast?latitude={lat}&longitude={lon}&current_weather=true";
            using var weatherResponse = await httpClient.GetAsync(weatherUrl, cancellationToken).ConfigureAwait(false);

            if (!weatherResponse.IsSuccessStatusCode)
            {
                return new WeatherDto(matchedName, 0, $"Weather lookup failed with status code {weatherResponse.StatusCode}.");
            }

            var weatherString = await weatherResponse.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
            using var weatherDocument = JsonDocument.Parse(weatherString);

            var currentWeather = weatherDocument.RootElement.GetProperty("current_weather");
            var temp = currentWeather.GetProperty("temperature").GetDecimal();
            var code = currentWeather.GetProperty("weathercode").GetInt32();

            var summary = GetWeatherSummary(code);
            return new WeatherDto(matchedName, temp, summary);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching Open-Meteo weather data for {Location}", location);
            return new WeatherDto(location, 0, $"Failed to retrieve weather data: {ex.Message}");
        }
    }

    private static string GetWeatherSummary(int code) => code switch
    {
        0 => "Clear sky",
        1 => "Mainly clear",
        2 => "Partly cloudy",
        3 => "Overcast",
        45 or 48 => "Foggy",
        51 or 53 or 55 => "Drizzle",
        61 or 63 or 65 => "Rainy",
        71 or 73 or 75 => "Snowy",
        80 or 81 or 82 => "Rain showers",
        95 or 96 or 99 => "Thunderstorm",
        _ => "Fair"
    };
}
