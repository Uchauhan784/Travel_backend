using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.Model;

namespace TravelMate.API.Controllers.Auth;

/// <summary>
/// Provides authentication endpoints.
/// </summary>
[Route("api/auth")]
public sealed class AuthController(IAuthManager authManager) : ControllerBase
{
    /// <summary>
    /// Registers a new user.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register(
        [FromQuery] string? fullName,
        [FromQuery] string? email,
        [FromQuery] string? password,
        [FromBody] RegisterRequestDto? bodyRequest,
        CancellationToken cancellationToken)
    {
        var name = !string.IsNullOrWhiteSpace(fullName) ? fullName : bodyRequest?.FullName;
        var mail = !string.IsNullOrWhiteSpace(email) ? email : bodyRequest?.Email;
        var pass = !string.IsNullOrWhiteSpace(password) ? password : bodyRequest?.Password;

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(mail) || string.IsNullOrWhiteSpace(pass))
        {
            return BadRequest(ApiResponse<AuthResponseDto>.Fail("FullName, Email, and Password are required."));
        }

        var request = new RegisterRequestDto(name, mail, pass);
        return Ok(await authManager.RegisterAsync(request, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>
    /// Authenticates a user.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(
        [FromQuery] string? email,
        [FromQuery] string? password,
        [FromBody] LoginRequestDto? bodyRequest,
        CancellationToken cancellationToken)
    {
        var mail = !string.IsNullOrWhiteSpace(email) ? email : bodyRequest?.Email;
        var pass = !string.IsNullOrWhiteSpace(password) ? password : bodyRequest?.Password;

        if (string.IsNullOrWhiteSpace(mail) || string.IsNullOrWhiteSpace(pass))
        {
            return BadRequest(ApiResponse<AuthResponseDto>.Fail("Email and Password are required."));
        }

        var request = new LoginRequestDto(mail, pass);
        return Ok(await authManager.LoginAsync(request, cancellationToken).ConfigureAwait(false));
    }
}
