using Microsoft.EntityFrameworkCore;
using TravelMate.DOMAIN.AI;
using TravelMate.DOMAIN.Auth;
using TravelMate.DOMAIN.Common;
using TravelMate.DOMAIN.Expense;
using TravelMate.DOMAIN.Packing;
using TravelMate.DOMAIN.Profile;
using TravelMate.DOMAIN.Trip;

namespace TravelMate.PERSISTENCE.Database.TravelMateDb;

/// <summary>
/// Entity Framework Core database context for TravelMateAI.
/// </summary>
public sealed class TravelMateDbContext(DbContextOptions<TravelMateDbContext> options) : DbContext(options)
{
    /// <summary>Gets the users table.</summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>Gets the trips table.</summary>
    public DbSet<Trip> Trips => Set<Trip>();

    /// <summary>Gets the trip days table.</summary>
    public DbSet<TripDay> TripDays => Set<TripDay>();

    /// <summary>Gets the expenses table.</summary>
    public DbSet<ExpenseItem> Expenses => Set<ExpenseItem>();

    /// <summary>Gets the packing items table.</summary>
    public DbSet<PackingItem> PackingItems => Set<PackingItem>();

    /// <summary>Gets the AI history table.</summary>
    public DbSet<AIHistory> AIHistory => Set<AIHistory>();

    /// <summary>Gets the user preferences table.</summary>
    public DbSet<UserPreference> UserPreferences => Set<UserPreference>();

    /// <inheritdoc />
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        return await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TravelMateDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
