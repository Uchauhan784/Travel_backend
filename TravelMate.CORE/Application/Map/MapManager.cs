using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Model;

namespace TravelMate.CORE.Application.Map;

/// <summary>
/// Handles map workflows.
/// </summary>
public sealed class MapManager(IMapProvider mapProvider) : IMapManager
{
    /// <inheritdoc />
    public async Task<ApiResponse<IReadOnlyList<PlaceSuggestionDto>>> SearchAsync(string query, CancellationToken cancellationToken)
        => ApiResponse<IReadOnlyList<PlaceSuggestionDto>>.Ok(await mapProvider.SearchAsync(query, cancellationToken).ConfigureAwait(false));
}
