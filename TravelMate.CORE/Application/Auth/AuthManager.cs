using TravelMate.DOMAIN.Auth;
using TravelMate.DOMAIN.Profile;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Messages;
using TravelMate.INTERFACE.Model;
using TravelMate.INTERFACE.Persistence;

namespace TravelMate.CORE.Application.Auth;

/// <summary>
/// Handles authentication business workflows.
/// </summary>
public sealed class AuthManager(
    IUserRepository userRepository,
    IUserPreferenceRepository preferenceRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService) : IAuthManager
{
    /// <inheritdoc />
    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken)
    {
        var existingUser = await userRepository.GetByEmailAsync(request.Email, cancellationToken).ConfigureAwait(false);
        if (existingUser is not null)
        {
            return ApiResponse<AuthResponseDto>.Fail("Email address is already registered.");
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHasher.Hash(request.Password)
        };

        await userRepository.AddAsync(user, cancellationToken).ConfigureAwait(false);
        await preferenceRepository.AddAsync(new UserPreference { UserId = user.Id }, cancellationToken).ConfigureAwait(false);
        return ApiResponse<AuthResponseDto>.Ok(jwtTokenService.CreateToken(user), "Registration completed.");
    }

    /// <inheritdoc />
    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), cancellationToken).ConfigureAwait(false);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return ApiResponse<AuthResponseDto>.Fail(MessageConstants.InvalidCredentials);
        }

        return ApiResponse<AuthResponseDto>.Ok(jwtTokenService.CreateToken(user), "Login completed.");
    }
}
