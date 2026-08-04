using TravelMate.DOMAIN.Common;

namespace TravelMate.DOMAIN.Packing;

/// <summary>
/// Represents an item in a trip packing list.
/// </summary>
public sealed class PackingItem : AuditableEntity
{
    /// <summary>
    /// Gets or sets the parent trip identifier.
    /// </summary>
    public Guid TripId { get; set; }

    /// <summary>
    /// Gets or sets the parent trip.
    /// </summary>
    public TravelMate.DOMAIN.Trip.Trip? Trip { get; set; }

    /// <summary>
    /// Gets or sets the item name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the item category.
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets a value indicating whether the item is packed.
    /// </summary>
    public bool IsPacked { get; set; }
}
