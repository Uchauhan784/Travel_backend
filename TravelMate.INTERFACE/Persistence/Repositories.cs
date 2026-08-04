using TravelMate.DOMAIN.AI;
using TravelMate.DOMAIN.Auth;
using TravelMate.DOMAIN.Expense;
using TravelMate.DOMAIN.Packing;
using TravelMate.DOMAIN.Profile;
using TravelMate.DOMAIN.Trip;

namespace TravelMate.INTERFACE.Persistence;

/// <summary>Provides user persistence operations.</summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>Gets a user by email address.</summary>
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
}

/// <summary>Provides trip persistence operations.</summary>
public interface ITripRepository : IRepository<Trip>
{
    /// <summary>Lists trips for a user.</summary>
    Task<IReadOnlyList<Trip>> GetByUserAsync(Guid userId, CancellationToken cancellationToken);
}

/// <summary>Provides expense persistence operations.</summary>
public interface IExpenseRepository : IRepository<ExpenseItem>
{
    /// <summary>Lists expenses for a trip.</summary>
    Task<IReadOnlyList<ExpenseItem>> GetByTripAsync(Guid tripId, CancellationToken cancellationToken);
}

/// <summary>Provides packing persistence operations.</summary>
public interface IPackingRepository : IRepository<PackingItem>
{
    /// <summary>Lists packing items for a trip.</summary>
    Task<IReadOnlyList<PackingItem>> GetByTripAsync(Guid tripId, CancellationToken cancellationToken);
}

/// <summary>Provides AI history persistence operations.</summary>
public interface IAIHistoryRepository : IRepository<AIHistory>
{
}

/// <summary>Provides user preference persistence operations.</summary>
public interface IUserPreferenceRepository : IRepository<UserPreference>
{
    /// <summary>Gets preferences for a user.</summary>
    Task<UserPreference?> GetByUserAsync(Guid userId, CancellationToken cancellationToken);
}
