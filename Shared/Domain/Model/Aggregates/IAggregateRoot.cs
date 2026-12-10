using Stripe.Payments.Platform.U20201B772.Shared.Domain.Model.Events;

namespace Stripe.Payments.Platform.U20201B772.Shared.Domain.Model.Aggregates;

/// <summary>
///     Contract for an aggregate root capable of recording domain events.
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public interface IAggregateRoot
{
    /// <summary>
    ///     Gets the domain events recorded by the aggregate root.
    /// </summary>
    IReadOnlyCollection<IEvent> DomainEvents { get; }

    /// <summary>
    ///     Clears all recorded domain events.
    /// </summary>
    void ClearDomainEvents();
}