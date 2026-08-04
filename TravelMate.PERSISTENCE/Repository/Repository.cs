using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TravelMate.DOMAIN.Common;
using TravelMate.INTERFACE.Persistence;
using TravelMate.PERSISTENCE.Database.TravelMateDb;

namespace TravelMate.PERSISTENCE.Repository;

/// <summary>
/// Generic Entity Framework repository implementation.
/// </summary>
public class Repository<TEntity>(TravelMateDbContext dbContext) : IRepository<TEntity>
    where TEntity : AuditableEntity
{
    /// <summary>Gets the database context.</summary>
    protected TravelMateDbContext DbContext { get; } = dbContext;

    /// <summary>Gets the entity set.</summary>
    protected DbSet<TEntity> Set => DbContext.Set<TEntity>();

    /// <inheritdoc />
    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await Set.FirstOrDefaultAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
        => await Set.Where(predicate).ToListAsync(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken)
    {
        await Set.AddAsync(entity, cancellationToken).ConfigureAwait(false);
        await DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return entity;
    }

    /// <inheritdoc />
    public async Task UpdateAsync(TEntity entity, CancellationToken cancellationToken)
    {
        Set.Update(entity);
        await DbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(TEntity entity, CancellationToken cancellationToken)
    {
        entity.IsDeleted = true;
        await UpdateAsync(entity, cancellationToken).ConfigureAwait(false);
    }
}
