using Microsoft.EntityFrameworkCore;
using Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using Stripe.Payments.Platform.U20201B772.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>
///     Application database context for the Stripe Payments Platform.
/// </summary>
/// <param name="options">The database context options.</param>
/// <remarks>Merly Salon Puerta</remarks>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        builder.AddInterceptors(new AuditableEntityInterceptor());
        base.OnConfiguring(builder);
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Merchants Context
        builder.ApplyMerchantsConfiguration();

        builder.UseSnakeCaseNamingConvention();
    }
}