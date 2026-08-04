namespace TravelMate.UTILITY.Enums;

/// <summary>
/// Represents the lifecycle status of a trip.
/// </summary>
public enum TripStatus
{
    /// <summary>The trip is being planned.</summary>
    Planning = 1,

    /// <summary>The trip is active.</summary>
    Active = 2,

    /// <summary>The trip has completed.</summary>
    Completed = 3,

    /// <summary>The trip was cancelled.</summary>
    Cancelled = 4
}
