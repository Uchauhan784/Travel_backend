using TravelMate.DOMAIN.Common;

namespace TravelMate.DOMAIN.Trip;

/// <summary>
/// Represents one day in a trip itinerary.
/// </summary>
public sealed class TripDay : AuditableEntity
{
    /// <summary>
    /// Gets or sets the parent trip identifier.
    /// </summary>
    public Guid TripId { get; set; }

    /// <summary>
    /// Gets or sets the parent trip.
    /// </summary>
    public Trip? Trip { get; set; }

    /// <summary>
    /// Gets or sets the day date.
    /// </summary>
    public DateOnly Date { get; set; }

    /// <summary>
    /// Gets or sets the itinerary notes.
    /// </summary>
    public string Plan { get; set; } = string.Empty;
}
