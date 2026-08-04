namespace TravelMate.DOMAIN.Weather;

/// <summary>
/// Represents weather data for a destination.
/// </summary>
public sealed class WeatherForecast
{
    /// <summary>
    /// Gets or sets the location name.
    /// </summary>
    public string Location { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the temperature in Celsius.
    /// </summary>
    public decimal TemperatureCelsius { get; set; }

    /// <summary>
    /// Gets or sets the weather summary.
    /// </summary>
    public string Summary { get; set; } = string.Empty;
}
