using Microsoft.AspNetCore.Mvc;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Model;

namespace TravelMate.API.Controllers.Common;

/// <summary>
/// Base API controller with authenticated user helpers.
/// </summary>
[ApiController]
public abstract class TravelMateControllerBase(ICurrentUserService currentUserService) : ControllerBase
{
    /// <summary>
    /// Gets the authenticated user identifier.
    /// </summary>
    protected Guid? CurrentUserId => currentUserService.UserId;

    /// <summary>
    /// Creates a standard unauthorized API response.
    /// </summary>
    protected ActionResult<ApiResponse<T>> UnauthorizedResponse<T>() => Unauthorized(ApiResponse<T>.Fail("Authentication is required."));
}
