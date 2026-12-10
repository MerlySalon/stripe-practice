using Cortex.Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Stripe.Payments.Platform.U20201B772.Shared.Domain.Model.Aggregates;

namespace Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;

/// <summary>
///     Interceptor that publishes the domain events recorded by aggregate roots when changes are saved.
/// </summary>
/// <param name="mediator">The Cortex mediator.</param>
/// <remarks>Merly Salon Puerta</remarks>
public sealed class DispatchDomainEventsInterceptor(IMediator mediator) : SaveChangesInterceptor
{
    /// <inheritdoc />
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        DispatchDomainEvents(eventData.Context).GetAwaiter().GetResult();
        return base.SavingChanges(eventData, result);
    }

    /// <inheritdoc />
    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        await DispatchDomainEvents(eventData.Context, cancellationToken);
        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private async Task DispatchDomainEvents(DbContext? context, CancellationToken cancellationToken = default)
    {
        if (context is null) return;

        var aggregateRoots = context.ChangeTracker
            .Entries<IAggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = aggregateRoots.SelectMany(a => a.DomainEvents).ToList();

        foreach (var aggregateRoot in aggregateRoots) aggregateRoot.ClearDomainEvents();

        foreach (var domainEvent in domainEvents) await mediator.PublishAsync(domainEvent, cancellationToken);
    }
}