using AutoMapper;
using TravelMate.DOMAIN.Expense;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.Messages;
using TravelMate.INTERFACE.Model;
using TravelMate.INTERFACE.Persistence;

namespace TravelMate.CORE.Application.Expense;

/// <summary>
/// Handles expense tracking business workflows.
/// </summary>
public sealed class ExpenseManager(IExpenseRepository expenseRepository, ITripRepository tripRepository, IMapper mapper) : IExpenseManager
{
    /// <inheritdoc />
    public async Task<ApiResponse<ExpenseDto>> AddAsync(Guid userId, CreateExpenseRequestDto request, CancellationToken cancellationToken)
    {
        if (!await UserOwnsTripAsync(userId, request.TripId, cancellationToken).ConfigureAwait(false))
        {
            return ApiResponse<ExpenseDto>.Fail(MessageConstants.NotFound);
        }

        var expense = mapper.Map<ExpenseItem>(request);
        await expenseRepository.AddAsync(expense, cancellationToken).ConfigureAwait(false);
        return ApiResponse<ExpenseDto>.Ok(mapper.Map<ExpenseDto>(expense), "Expense added.");
    }

    /// <inheritdoc />
    public async Task<ApiResponse<IReadOnlyList<ExpenseDto>>> ListAsync(Guid userId, Guid tripId, CancellationToken cancellationToken)
    {
        if (!await UserOwnsTripAsync(userId, tripId, cancellationToken).ConfigureAwait(false))
        {
            return ApiResponse<IReadOnlyList<ExpenseDto>>.Fail(MessageConstants.NotFound);
        }

        var expenses = await expenseRepository.GetByTripAsync(tripId, cancellationToken).ConfigureAwait(false);
        return ApiResponse<IReadOnlyList<ExpenseDto>>.Ok(mapper.Map<IReadOnlyList<ExpenseDto>>(expenses));
    }

    private async Task<bool> UserOwnsTripAsync(Guid userId, Guid tripId, CancellationToken cancellationToken)
    {
        var trip = await tripRepository.GetByIdAsync(tripId, cancellationToken).ConfigureAwait(false);
        return trip?.UserId == userId;
    }
}
