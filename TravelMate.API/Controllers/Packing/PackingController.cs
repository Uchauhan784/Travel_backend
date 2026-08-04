using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelMate.API.Controllers.Common;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Model;

namespace TravelMate.API.Controllers.Packing;

/// <summary>
/// Provides packing list endpoints.
/// </summary>
[Authorize]
[Route("api/packing")]
public sealed class PackingController(ICurrentUserService currentUserService, IPackingManager packingManager) : TravelMateControllerBase(currentUserService)
{
    /// <summary>Adds a packing item.</summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<PackingItemDto>>> Add(PackingItemRequestDto request, CancellationToken cancellationToken)
        => CurrentUserId is { } userId ? Ok(await packingManager.AddAsync(userId, request, cancellationToken).ConfigureAwait(false)) : UnauthorizedResponse<PackingItemDto>();

    /// <summary>Lists trip packing items.</summary>
    [HttpGet("trip/{tripId:guid}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PackingItemDto>>>> List(Guid tripId, CancellationToken cancellationToken)
        => CurrentUserId is { } userId ? Ok(await packingManager.ListAsync(userId, tripId, cancellationToken).ConfigureAwait(false)) : UnauthorizedResponse<IReadOnlyList<PackingItemDto>>();

    /// <summary>Updates packed state.</summary>
    [HttpPatch("{itemId:guid}/packed")]
    public async Task<ActionResult<ApiResponse<PackingItemDto>>> SetPacked(Guid itemId, SetPackingItemPackedRequestDto request, CancellationToken cancellationToken)
        => CurrentUserId is { } userId ? Ok(await packingManager.SetPackedAsync(userId, itemId, request.IsPacked, cancellationToken).ConfigureAwait(false)) : UnauthorizedResponse<PackingItemDto>();
}
