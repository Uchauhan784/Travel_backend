using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TravelMate.API.Controllers.Common;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.CrossCutting;
using TravelMate.INTERFACE.Model;

namespace TravelMate.API.Controllers.Expense;

/// <summary>
/// Provides expense tracking endpoints.
/// </summary>
[Authorize]
[Route("api/expenses")]
public sealed class ExpensesController(ICurrentUserService currentUserService, IExpenseManager expenseManager) : TravelMateControllerBase(currentUserService)
{
    /// <summary>Adds an expense.</summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<ExpenseDto>>> Add(CreateExpenseRequestDto request, CancellationToken cancellationToken)
        => CurrentUserId is { } userId ? Ok(await expenseManager.AddAsync(userId, request, cancellationToken).ConfigureAwait(false)) : UnauthorizedResponse<ExpenseDto>();

    /// <summary>Lists trip expenses.</summary>
    [HttpGet("trip/{tripId:guid}")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ExpenseDto>>>> List(Guid tripId, CancellationToken cancellationToken)
        => CurrentUserId is { } userId ? Ok(await expenseManager.ListAsync(userId, tripId, cancellationToken).ConfigureAwait(false)) : UnauthorizedResponse<IReadOnlyList<ExpenseDto>>();
}
