using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelMate.API.Controllers.Common;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Model;

namespace TravelMate.API.Controllers.Profile;

/// <summary>
/// Provides user profile endpoints.
/// </summary>
[Authorize]
[Route("api/profile")]
public sealed class ProfileController(ICurrentUserService currentUserService, IProfileManager profileManager) : TravelMateControllerBase(currentUserService)
{
    /// <summary>Gets the current user profile.</summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> Get(CancellationToken cancellationToken)
        => CurrentUserId is { } userId ? Ok(await profileManager.GetAsync(userId, cancellationToken).ConfigureAwait(false)) : UnauthorizedResponse<UserProfileDto>();

    /// <summary>Updates the current user profile.</summary>
    [HttpPut]
    public async Task<ActionResult<ApiResponse<UserProfileDto>>> Update(UpdateProfileRequestDto request, CancellationToken cancellationToken)
        => CurrentUserId is { } userId ? Ok(await profileManager.UpdateAsync(userId, request, cancellationToken).ConfigureAwait(false)) : UnauthorizedResponse<UserProfileDto>();
}
