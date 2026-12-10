namespace Stripe.Payments.Platform.U20201B772.Shared.Domain.Repositories;

/// <summary>
///     Base repository contract with the common operations for all repositories.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <remarks>Merly Salon Puerta</remarks>
public interface IBaseRepository<TEntity>
{
    /// <summary>Adds an entity.</summary>
    /// <param name="entity">The entity to add.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Finds an entity by its id.</summary>
    /// <param name="id">The entity id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entity if found; otherwise null.</returns>
    Task<TEntity?> FindByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>Marks an entity as updated.</summary>
    /// <param name="entity">The entity to update.</param>
    void Update(TEntity entity);

    /// <summary>Removes an entity.</summary>
    /// <param name="entity">The entity to remove.</param>
    void Remove(TEntity entity);

    /// <summary>Lists all entities without change tracking.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>All the entities.</returns>
    Task<IEnumerable<TEntity>> ListAsync(CancellationToken cancellationToken = default);
}