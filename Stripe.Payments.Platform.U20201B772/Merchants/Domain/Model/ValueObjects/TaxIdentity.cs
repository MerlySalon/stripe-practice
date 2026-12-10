namespace Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.ValueObjects;

/// <summary>
///     Value object with the tax identity of a merchant.
/// </summary>
/// <param name="TaxId">The tax identifier.</param>
/// <param name="CountryCode">The country code (ISO 3166 alpha-2).</param>
/// <remarks>Merly Salon Puerta</remarks>
public record TaxIdentity(string TaxId, string CountryCode)
{
    public TaxIdentity() : this(string.Empty, string.Empty)
    {
    }
}