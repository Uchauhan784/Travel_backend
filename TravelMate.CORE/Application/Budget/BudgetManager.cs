using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.Model;

namespace TravelMate.CORE.Application.Budget;

/// <summary>
/// Handles budget planning workflows.
/// </summary>
public sealed class BudgetManager : IBudgetManager
{
    /// <inheritdoc />
    public Task<ApiResponse<BudgetPlanDto>> PlanAsync(BudgetPlanRequestDto request, CancellationToken cancellationToken)
    {
        var accommodation = Math.Round(request.BudgetAmount * 0.40m, 2);
        var food = Math.Round(request.BudgetAmount * 0.25m, 2);
        var transport = Math.Round(request.BudgetAmount * 0.20m, 2);
        var activities = request.BudgetAmount - accommodation - food - transport;
        var dto = new BudgetPlanDto(accommodation, food, transport, activities, request.BudgetAmount, $"Estimated budget for {request.Days} days in {request.Destination}.");
        return Task.FromResult(ApiResponse<BudgetPlanDto>.Ok(dto));
    }
}
