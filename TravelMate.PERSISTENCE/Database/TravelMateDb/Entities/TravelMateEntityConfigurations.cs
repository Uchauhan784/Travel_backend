using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TravelMate.DOMAIN.AI;
using TravelMate.DOMAIN.Auth;
using TravelMate.DOMAIN.Expense;
using TravelMate.DOMAIN.Packing;
using TravelMate.DOMAIN.Profile;
using TravelMate.DOMAIN.Trip;

namespace TravelMate.PERSISTENCE.Database.TravelMateDb.Entities;

/// <summary>Configures the users table.</summary>
public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(256).IsRequired();
        builder.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
        builder.HasIndex(x => x.Email).IsUnique();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>Configures the trips table.</summary>
public sealed class TripConfiguration : IEntityTypeConfiguration<Trip>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<Trip> builder)
    {
        builder.ToTable("Trips");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Destination).HasMaxLength(160).IsRequired();
        builder.Property(x => x.BudgetAmount).HasPrecision(18, 2);
        builder.HasOne(x => x.User).WithMany(x => x.Trips).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>Configures the trip days table.</summary>
public sealed class TripDayConfiguration : IEntityTypeConfiguration<TripDay>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<TripDay> builder)
    {
        builder.ToTable("TripDays");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Plan).HasMaxLength(4000).IsRequired();
        builder.HasOne(x => x.Trip).WithMany(x => x.Days).HasForeignKey(x => x.TripId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>Configures the expenses table.</summary>
public sealed class ExpenseConfiguration : IEntityTypeConfiguration<ExpenseItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ExpenseItem> builder)
    {
        builder.ToTable("Expenses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.Currency).HasMaxLength(3).IsRequired();
        builder.HasOne(x => x.Trip).WithMany(x => x.Expenses).HasForeignKey(x => x.TripId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>Configures the packing items table.</summary>
public sealed class PackingItemConfiguration : IEntityTypeConfiguration<PackingItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PackingItem> builder)
    {
        builder.ToTable("PackingItems");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Category).HasMaxLength(80).IsRequired();
        builder.HasOne(x => x.Trip).WithMany(x => x.PackingItems).HasForeignKey(x => x.TripId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>Configures the AI history table.</summary>
public sealed class AIHistoryConfiguration : IEntityTypeConfiguration<AIHistory>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<AIHistory> builder)
    {
        builder.ToTable("AIHistory");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Feature).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Prompt).HasMaxLength(4000).IsRequired();
        builder.Property(x => x.Response).HasMaxLength(8000).IsRequired();
        builder.HasOne(x => x.Trip).WithMany().HasForeignKey(x => x.TripId).OnDelete(DeleteBehavior.SetNull);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

/// <summary>Configures the user preferences table.</summary>
public sealed class UserPreferenceConfiguration : IEntityTypeConfiguration<UserPreference>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<UserPreference> builder)
    {
        builder.ToTable("UserPreferences");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TravelStyle).HasMaxLength(80).IsRequired();
        builder.Property(x => x.DietaryPreference).HasMaxLength(200);
        builder.Property(x => x.AccessibilityNotes).HasMaxLength(500);
        builder.HasOne(x => x.User).WithOne(x => x.Preference).HasForeignKey<UserPreference>(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => x.UserId).IsUnique();
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
