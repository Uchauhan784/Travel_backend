using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.Model;

namespace TravelMate.API.Controllers.Map;

/// <summary>
/// Provides map endpoints.
/// </summary>
[Route("api/maps")]
public sealed class MapController(IMapManager mapManager) : ControllerBase
{
    /// <summary>Searches places.</summary>
    [HttpGet("search")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PlaceSuggestionDto>>>> Search([FromQuery] string query, CancellationToken cancellationToken)
        => Ok(await mapManager.SearchAsync(query, cancellationToken).ConfigureAwait(false));
}
