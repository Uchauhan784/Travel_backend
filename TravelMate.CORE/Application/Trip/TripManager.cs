using AutoMapper;
using TravelMate.DOMAIN.Trip;
using TravelMate.INTERFACE.Application;
using TravelMate.INTERFACE.Messages;
using TravelMate.INTERFACE.Model;
using TravelMate.INTERFACE.Persistence;

namespace TravelMate.CORE.Application.Trip;

/// <summary>
/// Handles trip management business workflows.
/// </summary>
public sealed class TripManager(ITripRepository tripRepository, IMapper mapper) : ITripManager
{
    /// <inheritdoc />
    public async Task<ApiResponse<TripDto>> CreateAsync(Guid userId, CreateTripRequestDto request, CancellationToken cancellationToken)
    {
        var trip = mapper.Map<TravelMate.DOMAIN.Trip.Trip>(request);
        trip.UserId = userId;
        await tripRepository.AddAsync(trip, cancellationToken).ConfigureAwait(false);
        return ApiResponse<TripDto>.Ok(mapper.Map<TripDto>(trip), "Trip created.");
    }

    /// <inheritdoc />
    public async Task<ApiResponse<TripDto>> GetAsync(Guid userId, Guid tripId, CancellationToken cancellationToken)
    {
        var trip = await GetOwnedTripAsync(userId, tripId, cancellationToken).ConfigureAwait(false);
        return trip is null
            ? ApiResponse<TripDto>.Fail(MessageConstants.NotFound)
            : ApiResponse<TripDto>.Ok(mapper.Map<TripDto>(trip));
    }

    /// <inheritdoc />
    public async Task<ApiResponse<IReadOnlyList<TripDto>>> ListAsync(Guid userId, CancellationToken cancellationToken)
    {
        var trips = await tripRepository.GetByUserAsync(userId, cancellationToken).ConfigureAwait(false);
        return ApiResponse<IReadOnlyList<TripDto>>.Ok(mapper.Map<IReadOnlyList<TripDto>>(trips));
    }

    /// <inheritdoc />
    public async Task<ApiResponse<TripDto>> UpdateAsync(Guid userId, Guid tripId, UpdateTripRequestDto request, CancellationToken cancellationToken)
    {
        var trip = await GetOwnedTripAsync(userId, tripId, cancellationToken).ConfigureAwait(false);
        if (trip is null)
        {
            return ApiResponse<TripDto>.Fail(MessageConstants.NotFound);
        }

        mapper.Map(request, trip);
        await tripRepository.UpdateAsync(trip, cancellationToken).ConfigureAwait(false);
        return ApiResponse<TripDto>.Ok(mapper.Map<TripDto>(trip), "Trip updated.");
    }

    /// <inheritdoc />
    public async Task<ApiResponse<bool>> DeleteAsync(Guid userId, Guid tripId, CancellationToken cancellationToken)
    {
        var trip = await GetOwnedTripAsync(userId, tripId, cancellationToken).ConfigureAwait(false);
        if (trip is null)
        {
            return ApiResponse<bool>.Fail(MessageConstants.NotFound);
        }

        await tripRepository.DeleteAsync(trip, cancellationToken).ConfigureAwait(false);
        return ApiResponse<bool>.Ok(true, "Trip deleted.");
    }

    private async Task<TravelMate.DOMAIN.Trip.Trip?> GetOwnedTripAsync(Guid userId, Guid tripId, CancellationToken cancellationToken)
    {
        var trip = await tripRepository.GetByIdAsync(tripId, cancellationToken).ConfigureAwait(false);
        return trip?.UserId == userId ? trip : null;
    }
}
