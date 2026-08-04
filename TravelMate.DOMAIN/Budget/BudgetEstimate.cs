namespace TravelMate.DOMAIN.Budget;

/// <summary>
/// Represents an estimated trip budget.
/// </summary>
public sealed class BudgetEstimate
{
    /// <summary>
    /// Gets or sets the accommodation estimate.
    /// </summary>
    public decimal Accommodation { get; set; }

    /// <summary>
    /// Gets or sets the food estimate.
    /// </summary>
    public decimal Food { get; set; }

    /// <summary>
    /// Gets or sets the transport estimate.
    /// </summary>
    public decimal Transport { get; set; }

    /// <summary>
    /// Gets or sets the activity estimate.
    /// </summary>
    public decimal Activities { get; set; }

    /// <summary>
    /// Gets or sets the total estimate.
    /// </summary>
    public decimal Total => Accommodation + Food + Transport + Activities;
}
