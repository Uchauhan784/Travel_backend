using TravelMate.DOMAIN.Common;
using TravelMate.UTILITY.Enums;

namespace TravelMate.DOMAIN.Expense;

/// <summary>
/// Represents an expense logged against a trip.
/// </summary>
public sealed class ExpenseItem : AuditableEntity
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
    /// Gets or sets the expense title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the category.
    /// </summary>
    public ExpenseCategory Category { get; set; }

    /// <summary>
    /// Gets or sets the amount.
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Gets or sets the three-letter currency code.
    /// </summary>
    public string Currency { get; set; } = "USD";

    /// <summary>
    /// Gets or sets the expense date.
    /// </summary>
    public DateOnly ExpenseDate { get; set; }
}
