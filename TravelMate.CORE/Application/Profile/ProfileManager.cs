using AutoMapper;
using TravelMate.DOMAIN.Profile;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.Messages;
using TravelMate.INTERFACE.Model;
using TravelMate.INTERFACE.Persistence;

namespace TravelMate.CORE.Application.Profile;

/// <summary>
/// Handles user profile workflows.
/// </summary>
public sealed class ProfileManager(
    IUserRepository userRepository,
    IUserPreferenceRepository preferenceRepository,
    IMapper mapper) : IProfileManager
{
    /// <inheritdoc />
    public async Task<ApiResponse<UserProfileDto>> GetAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken).ConfigureAwait(false);
        if (user is null)
        {
            return ApiResponse<UserProfileDto>.Fail(MessageConstants.NotFound);
        }

        user.Preference = await preferenceRepository.GetByUserAsync(userId, cancellationToken).ConfigureAwait(false);
        return ApiResponse<UserProfileDto>.Ok(mapper.Map<UserProfileDto>(user));
    }

    /// <inheritdoc />
    public async Task<ApiResponse<UserProfileDto>> UpdateAsync(Guid userId, UpdateProfileRequestDto request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken).ConfigureAwait(false);
        if (user is null)
        {
            return ApiResponse<UserProfileDto>.Fail(MessageConstants.NotFound);
        }

        user.FullName = request.FullName.Trim();
        await userRepository.UpdateAsync(user, cancellationToken).ConfigureAwait(false);

        var preference = await preferenceRepository.GetByUserAsync(userId, cancellationToken).ConfigureAwait(false);
        var isNewPreference = preference is null;
        preference ??= new UserPreference { UserId = userId };

        preference.TravelStyle = request.TravelStyle.Trim();
        preference.DietaryPreference = request.DietaryPreference.Trim();
        preference.AccessibilityNotes = request.AccessibilityNotes.Trim();

        if (isNewPreference)
        {
            await preferenceRepository.AddAsync(preference, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await preferenceRepository.UpdateAsync(preference, cancellationToken).ConfigureAwait(false);
        }

        user.Preference = preference;
        return ApiResponse<UserProfileDto>.Ok(mapper.Map<UserProfileDto>(user), "Profile updated.");
    }
}
