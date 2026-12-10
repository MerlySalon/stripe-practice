namespace Stripe.Payments.Platform.U20201B772.Shared.Domain.Repositories;

/// <summary>
///     Unit of work contract used to commit changes.
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public interface IUnitOfWork
{
    /// <summary>Saves all pending changes.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    Task CompleteAsync(CancellationToken cancellationToken = default);
}