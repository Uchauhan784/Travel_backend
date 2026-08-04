using TravelMate.DOMAIN.Auth;
using TravelMate.DOMAIN.Common;

namespace TravelMate.DOMAIN.Profile;

/// <summary>
/// Represents user travel preferences.
/// </summary>
public sealed class UserPreference : AuditableEntity
{
    /// <summary>
    /// Gets or sets the owning user identifier.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the owning user.
    /// </summary>
    public User? User { get; set; }

    /// <summary>
    /// Gets or sets preferred travel style.
    /// </summary>
    public string TravelStyle { get; set; } = "Balanced";

    /// <summary>
    /// Gets or sets dietary preferences.
    /// </summary>
    public string DietaryPreference { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets accessibility notes.
    /// </summary>
    public string AccessibilityNotes { get; set; } = string.Empty;
}
