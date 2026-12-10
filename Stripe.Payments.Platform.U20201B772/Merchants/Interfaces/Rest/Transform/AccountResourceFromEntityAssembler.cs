using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U20201B772.Merchants.Interfaces.Rest.Resources;

namespace Stripe.Payments.Platform.U20201B772.Merchants.Interfaces.Rest.Transform;

/// <summary>
///     Assembler that transforms an Account aggregate into an AccountResource.
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public static class AccountResourceFromEntityAssembler
{
    /// <summary>Converts an Account into an AccountResource.</summary>
    /// <param name="entity">The account aggregate.</param>
    /// <returns>The account resource.</returns>
    public static AccountResource ToResourceFromEntity(Account entity)
    {
        return new AccountResource(
            entity.Id,
            entity.BusinessName,
            entity.TaxIdentity.TaxId,
            entity.TaxIdentity.CountryCode,
            entity.AccountStatus.ToString(),
            entity.TotalProcessedPayment.Amount,
            entity.TotalProcessedPayment.Currency,
            entity.LastTransactionDate);
    }
}