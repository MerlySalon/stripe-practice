using Stripe.Payments.Platform.U20201B772.Shared.Domain.Repositories;
using Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

namespace Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     Unit of work implementation that saves the changes of the database context.
/// </summary>
/// <param name="context">The database context.</param>
/// <remarks>Merly Salon Puerta</remarks>
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    /// <inheritdoc />
    public async Task CompleteAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}