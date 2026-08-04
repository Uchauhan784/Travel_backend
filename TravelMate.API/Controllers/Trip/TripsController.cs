using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelMate.API.Controllers.Common;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Model;

namespace TravelMate.API.Controllers.Trip;

/// <summary>
/// Provides trip management endpoints.
/// </summary>
[Authorize]
[Route("api/trips")]
public sealed class TripsController(ICurrentUserService currentUserService, ITripManager tripManager) : TravelMateControllerBase(currentUserService)
{
    /// <summary>Creates a trip.</summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<TripDto>>> Create(CreateTripRequestDto request, CancellationToken cancellationToken)
        => CurrentUserId is { } userId ? Ok(await tripManager.CreateAsync(userId, request, cancellationToken).ConfigureAwait(false)) : UnauthorizedResponse<TripDto>();

    /// <summary>Lists current user trips.</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<TripDto>>>> List(CancellationToken cancellationToken)
        => CurrentUserId is { } userId ? Ok(await tripManager.ListAsync(userId, cancellationToken).ConfigureAwait(false)) : UnauthorizedResponse<IReadOnlyList<TripDto>>();

    /// <summary>Gets a trip.</summary>
    [HttpGet("{tripId:guid}")]
    public async Task<ActionResult<ApiResponse<TripDto>>> Get(Guid tripId, CancellationToken cancellationToken)
        => CurrentUserId is { } userId ? Ok(await tripManager.GetAsync(userId, tripId, cancellationToken).ConfigureAwait(false)) : UnauthorizedResponse<TripDto>();

    /// <summary>Updates a trip.</summary>
    [HttpPut("{tripId:guid}")]
    public async Task<ActionResult<ApiResponse<TripDto>>> Update(Guid tripId, UpdateTripRequestDto request, CancellationToken cancellationToken)
        => CurrentUserId is { } userId ? Ok(await tripManager.UpdateAsync(userId, tripId, request, cancellationToken).ConfigureAwait(false)) : UnauthorizedResponse<TripDto>();

    /// <summary>Deletes a trip.</summary>
    [HttpDelete("{tripId:guid}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid tripId, CancellationToken cancellationToken)
        => CurrentUserId is { } userId ? Ok(await tripManager.DeleteAsync(userId, tripId, cancellationToken).ConfigureAwait(false)) : UnauthorizedResponse<bool>();
}
