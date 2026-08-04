using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.Model;

namespace TravelMate.API.Controllers.Budget;

/// <summary>
/// Provides AI budget planning endpoints.
/// </summary>
[Route("api/budget")]
public sealed class BudgetController(IBudgetManager budgetManager) : ControllerBase
{
    /// <summary>Creates a budget plan.</summary>
    [HttpGet("plan")]
    [HttpPost("plan")]
    public async Task<ActionResult<ApiResponse<BudgetPlanDto>>> Plan(
        [FromQuery] string? destination,
        [FromQuery] int? days,
        [FromQuery] decimal? budgetAmount,
        [FromBody] BudgetPlanRequestDto? bodyRequest,
        CancellationToken cancellationToken)
    {
        var finalDestination = !string.IsNullOrWhiteSpace(destination) ? destination : (bodyRequest?.Destination ?? "Delhi");
        var finalDays = days.HasValue && days.Value > 0 ? days.Value : (bodyRequest?.Days > 0 ? bodyRequest.Days : 3);
        var finalBudget = budgetAmount.HasValue && budgetAmount.Value > 0 ? budgetAmount.Value : (bodyRequest?.BudgetAmount > 0 ? bodyRequest.BudgetAmount : 5000m);

        var request = new BudgetPlanRequestDto(finalDestination, finalDays, finalBudget);
        return Ok(await budgetManager.PlanAsync(request, cancellationToken).ConfigureAwait(false));
    }
}
