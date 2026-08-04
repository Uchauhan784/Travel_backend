using TravelMate.DOMAIN.Common;
using TravelMate.DOMAIN.Profile;
using TravelMate.DOMAIN.Trip;

namespace TravelMate.DOMAIN.Auth;

/// <summary>
/// Represents an application user.
/// </summary>
public sealed class User : AuditableEntity
{
    /// <summary>
    /// Gets or sets the user's full name.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the unique email address.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the password hash.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the user's trips.
    /// </summary>
    public ICollection<TravelMate.DOMAIN.Trip.Trip> Trips { get; set; } = [];

    /// <summary>
    /// Gets or sets the user's preferences.
    /// </summary>
    public UserPreference? Preference { get; set; }
}
