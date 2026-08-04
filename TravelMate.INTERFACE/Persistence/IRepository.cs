using System.Linq.Expressions;
using TravelMate.DOMAIN.Common;

namespace TravelMate.INTERFACE.Persistence;

/// <summary>
/// Defines generic repository operations for aggregate persistence.
/// </summary>
public interface IRepository<TEntity> where TEntity : AuditableEntity
{
    /// <summary>Gets an entity by identifier.</summary>
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Lists entities matching a predicate.</summary>
    Task<IReadOnlyList<TEntity>> ListAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken);

    /// <summary>Adds a new entity.</summary>
    Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken);

    /// <summary>Updates an entity.</summary>
    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken);

    /// <summary>Soft deletes an entity.</summary>
    Task DeleteAsync(TEntity entity, CancellationToken cancellationToken);
}
