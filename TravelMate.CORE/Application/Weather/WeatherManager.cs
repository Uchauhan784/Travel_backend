using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Model;

namespace TravelMate.CORE.Application.Weather;

/// <summary>
/// Handles weather workflows.
/// </summary>
public sealed class WeatherManager(IWeatherProvider weatherProvider) : IWeatherManager
{
    /// <inheritdoc />
    public async Task<ApiResponse<WeatherDto>> GetAsync(string location, CancellationToken cancellationToken)
        => ApiResponse<WeatherDto>.Ok(await weatherProvider.GetWeatherAsync(location, cancellationToken).ConfigureAwait(false));
}
