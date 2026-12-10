using Stripe.Payments.Platform.U20201B772.Shared.Domain.Model.Events;

namespace Stripe.Payments.Platform.U20201B772.Shared.Domain.Model.Aggregates.Internal;

/// <summary>
///     Base class for aggregate roots. Manages the domain events collection.
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public abstract class AggregateRoot : IAggregateRoot
{
    private readonly List<IEvent> _domainEvents = [];

    /// <inheritdoc />
    public IReadOnlyCollection<IEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    ///     Records a domain event to be dispatched when changes are saved.
    /// </summary>
    /// <param name="domainEvent">The domain event to record.</param>
    protected void AddDomainEvent(IEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    /// <inheritdoc />
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}