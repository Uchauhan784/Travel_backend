using TravelMate.DOMAIN.Common;

namespace TravelMate.DOMAIN.AI;

/// <summary>
/// Stores AI request and response history.
/// </summary>
public sealed class AIHistory : AuditableEntity
{
    /// <summary>
    /// Gets or sets the user identifier.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the related trip identifier when available.
    /// </summary>
    public Guid? TripId { get; set; }

    /// <summary>
    /// Gets or sets the related trip.
    /// </summary>
    public TravelMate.DOMAIN.Trip.Trip? Trip { get; set; }

    /// <summary>
    /// Gets or sets the AI feature name.
    /// </summary>
    public string Feature { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the prompt sent to the provider.
    /// </summary>
    public string Prompt { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the AI response.
    /// </summary>
    public string Response { get; set; } = string.Empty;
}
