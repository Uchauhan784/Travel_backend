using TravelMate.DOMAIN.Auth;
using TravelMate.DOMAIN.Common;
using TravelMate.DOMAIN.Expense;
using TravelMate.DOMAIN.Packing;
using TravelMate.UTILITY.Enums;

namespace TravelMate.DOMAIN.Trip;

/// <summary>
/// Represents a travel plan created by a user.
/// </summary>
public sealed class Trip : AuditableEntity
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
    /// Gets or sets the trip title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the destination.
    /// </summary>
    public string Destination { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the start date.
    /// </summary>
    public DateOnly StartDate { get; set; }

    /// <summary>
    /// Gets or sets the end date.
    /// </summary>
    public DateOnly EndDate { get; set; }

    /// <summary>
    /// Gets or sets the budget amount.
    /// </summary>
    public decimal BudgetAmount { get; set; }

    /// <summary>
    /// Gets or sets the trip status.
    /// </summary>
    public TripStatus Status { get; set; } = TripStatus.Planning;

    /// <summary>
    /// Gets or sets daily itinerary entries.
    /// </summary>
    public ICollection<TripDay> Days { get; set; } = [];

    /// <summary>
    /// Gets or sets expenses for the trip.
    /// </summary>
    public ICollection<ExpenseItem> Expenses { get; set; } = [];

    /// <summary>
    /// Gets or sets packing items for the trip.
    /// </summary>
    public ICollection<PackingItem> PackingItems { get; set; } = [];
}
