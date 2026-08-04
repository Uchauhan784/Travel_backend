using Microsoft.EntityFrameworkCore;
using TravelMate.DOMAIN.AI;
using TravelMate.DOMAIN.Auth;
using TravelMate.DOMAIN.Expense;
using TravelMate.DOMAIN.Packing;
using TravelMate.DOMAIN.Profile;
using TravelMate.DOMAIN.Trip;
using TravelMate.INTERFACE.Persistence;
using TravelMate.PERSISTENCE.Database.TravelMateDb;

namespace TravelMate.PERSISTENCE.Repository;

/// <summary>Entity Framework user repository.</summary>
public sealed class UserRepository(TravelMateDbContext dbContext) : Repository<User>(dbContext), IUserRepository
{
    /// <inheritdoc />
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        => await Set.Include(x => x.Preference)
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken)
            .ConfigureAwait(false);
}

/// <summary>Entity Framework trip repository.</summary>
public sealed class TripRepository(TravelMateDbContext dbContext) : Repository<Trip>(dbContext), ITripRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<Trip>> GetByUserAsync(Guid userId, CancellationToken cancellationToken)
        => await Set.Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}

/// <summary>Entity Framework expense repository.</summary>
public sealed class ExpenseRepository(TravelMateDbContext dbContext) : Repository<ExpenseItem>(dbContext), IExpenseRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<ExpenseItem>> GetByTripAsync(Guid tripId, CancellationToken cancellationToken)
        => await Set.Where(x => x.TripId == tripId)
            .OrderByDescending(x => x.ExpenseDate)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}

/// <summary>Entity Framework packing repository.</summary>
public sealed class PackingRepository(TravelMateDbContext dbContext) : Repository<PackingItem>(dbContext), IPackingRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<PackingItem>> GetByTripAsync(Guid tripId, CancellationToken cancellationToken)
        => await Set.Where(x => x.TripId == tripId)
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Name)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}

/// <summary>Entity Framework AI history repository.</summary>
public sealed class AIHistoryRepository(TravelMateDbContext dbContext) : Repository<AIHistory>(dbContext), IAIHistoryRepository
{
}

/// <summary>Entity Framework user preference repository.</summary>
public sealed class UserPreferenceRepository(TravelMateDbContext dbContext) : Repository<UserPreference>(dbContext), IUserPreferenceRepository
{
    /// <inheritdoc />
    public async Task<UserPreference?> GetByUserAsync(Guid userId, CancellationToken cancellationToken)
        => await Set.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false);
}
