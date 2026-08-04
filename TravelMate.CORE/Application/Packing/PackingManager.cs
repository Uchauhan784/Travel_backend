using AutoMapper;
using TravelMate.DOMAIN.Packing;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.Messages;
using TravelMate.INTERFACE.Model;
using TravelMate.INTERFACE.Persistence;

namespace TravelMate.CORE.Application.Packing;

/// <summary>
/// Handles packing list business workflows.
/// </summary>
public sealed class PackingManager(IPackingRepository packingRepository, ITripRepository tripRepository, IMapper mapper) : IPackingManager
{
    /// <inheritdoc />
    public async Task<ApiResponse<PackingItemDto>> AddAsync(Guid userId, PackingItemRequestDto request, CancellationToken cancellationToken)
    {
        if (!await UserOwnsTripAsync(userId, request.TripId, cancellationToken).ConfigureAwait(false))
        {
            return ApiResponse<PackingItemDto>.Fail(MessageConstants.NotFound);
        }

        var item = mapper.Map<PackingItem>(request);
        await packingRepository.AddAsync(item, cancellationToken).ConfigureAwait(false);
        return ApiResponse<PackingItemDto>.Ok(mapper.Map<PackingItemDto>(item), "Packing item added.");
    }

    /// <inheritdoc />
    public async Task<ApiResponse<IReadOnlyList<PackingItemDto>>> ListAsync(Guid userId, Guid tripId, CancellationToken cancellationToken)
    {
        if (!await UserOwnsTripAsync(userId, tripId, cancellationToken).ConfigureAwait(false))
        {
            return ApiResponse<IReadOnlyList<PackingItemDto>>.Fail(MessageConstants.NotFound);
        }

        var items = await packingRepository.GetByTripAsync(tripId, cancellationToken).ConfigureAwait(false);
        return ApiResponse<IReadOnlyList<PackingItemDto>>.Ok(mapper.Map<IReadOnlyList<PackingItemDto>>(items));
    }

    /// <inheritdoc />
    public async Task<ApiResponse<PackingItemDto>> SetPackedAsync(Guid userId, Guid itemId, bool isPacked, CancellationToken cancellationToken)
    {
        var item = await packingRepository.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false);
        if (item is null || !await UserOwnsTripAsync(userId, item.TripId, cancellationToken).ConfigureAwait(false))
        {
            return ApiResponse<PackingItemDto>.Fail(MessageConstants.NotFound);
        }

        item.IsPacked = isPacked;
        await packingRepository.UpdateAsync(item, cancellationToken).ConfigureAwait(false);
        return ApiResponse<PackingItemDto>.Ok(mapper.Map<PackingItemDto>(item), "Packing item updated.");
    }

    private async Task<bool> UserOwnsTripAsync(Guid userId, Guid tripId, CancellationToken cancellationToken)
    {
        var trip = await tripRepository.GetByIdAsync(tripId, cancellationToken).ConfigureAwait(false);
        return trip?.UserId == userId;
    }
}
