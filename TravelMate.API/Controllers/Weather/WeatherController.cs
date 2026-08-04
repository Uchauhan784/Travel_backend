using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.Model;

namespace TravelMate.API.Controllers.Weather;

/// <summary>
/// Provides weather endpoints.
/// </summary>
[Route("api/weather")]
public sealed class WeatherController(IWeatherManager weatherManager) : ControllerBase
{
    /// <summary>Gets weather by location.</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<WeatherDto>>> Get([FromQuery] string location, CancellationToken cancellationToken)
        => Ok(await weatherManager.GetAsync(location, cancellationToken).ConfigureAwait(false));
}
