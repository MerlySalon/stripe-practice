using Microsoft.EntityFrameworkCore;
using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.ValueObjects;

namespace Stripe.Payments.Platform.U20201B772.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Seeding;

/// <summary>
///     Seeds the initial accounts, used by UseSeeding and UseAsyncSeeding.
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public static class MerchantsDataSeeder
{
    private static IEnumerable<Account> InitialAccounts() =>
    [
        new(1, "Retail Corp", "TX-991", "PE", EAccountStatus.Verified, 0.0m, "USD"),
        new(2, "Tech Services", "TX-882", "US", EAccountStatus.Verified, 0.0m, "USD"),
        new(3, "Global Goods", "TX-773", "ES", EAccountStatus.Suspended, 0.0m, "USD"),
        new(4, "Innovative Solutions", "TX-664", "MX", EAccountStatus.Verified, 0.0m, "USD"),
        new(5, "Creative Studio", "TX-555", "CL", EAccountStatus.Verified, 0.0m, "USD")
    ];

    /// <summary>Seeds the accounts asynchronously if the table is empty.</summary>
    /// <param name="context">The database context.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        if (await context.Set<Account>().AnyAsync(cancellationToken)) return;
        await context.Set<Account>().AddRangeAsync(InitialAccounts(), cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Seeds the accounts synchronously if the table is empty.</summary>
    /// <param name="context">The database context.</param>
    public static void Seed(DbContext context)
    {
        if (context.Set<Account>().Any()) return;
        context.Set<Account>().AddRange(InitialAccounts());
        context.SaveChanges();
    }
}