using Cortex.Mediator.Notifications;
using Stripe.Payments.Platform.U20201B772.Shared.Domain.Model.Events;

namespace Stripe.Payments.Platform.U20201B772.Shared.Application.Internal.EventHandlers;

/// <summary>
///     Contract for domain event handlers, based on Cortex.Mediator notification handlers.
/// </summary>
/// <typeparam name="TEvent">The event type.</typeparam>
/// <remarks>Merly Salon Puerta</remarks>
public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}