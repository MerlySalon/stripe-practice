using Microsoft.EntityFrameworkCore;
using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.Aggregates;

namespace Stripe.Payments.Platform.U20201B772.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
///     Fluent API configuration for the Merchants bounded context.
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     Applies the object-relational mapping of the Account aggregate.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyMerchantsConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Account>().HasKey(a => a.Id);
        builder.Entity<Account>().Property(a => a.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Account>().Property(a => a.BusinessName).IsRequired().HasMaxLength(120);
        builder.Entity<Account>().Property(a => a.AccountStatus).HasConversion<string>().IsRequired().HasMaxLength(20);
        builder.Entity<Account>().Property(a => a.LastTransactionDate);

        builder.Entity<Account>().OwnsOne(a => a.TaxIdentity, t =>
        {
            t.WithOwner().HasForeignKey("Id");
            t.Property(p => p.TaxId).HasColumnName("TaxId").IsRequired().HasMaxLength(30);
            t.Property(p => p.CountryCode).HasColumnName("CountryCode").IsRequired().HasMaxLength(2);
        });
        builder.Entity<Account>().Navigation(a => a.TaxIdentity).IsRequired();

        builder.Entity<Account>().OwnsOne(a => a.TotalProcessedPayment, m =>
        {
            m.WithOwner().HasForeignKey("Id");
            m.Property(p => p.Amount).HasColumnName("TotalProcessedAmount").HasPrecision(18, 2).IsRequired();
            m.Property(p => p.Currency).HasColumnName("TotalProcessedCurrency").IsRequired().HasMaxLength(3);
        });
        builder.Entity<Account>().Navigation(a => a.TotalProcessedPayment).IsRequired();
    }
}