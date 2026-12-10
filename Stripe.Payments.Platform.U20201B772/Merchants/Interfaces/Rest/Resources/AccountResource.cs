namespace Stripe.Payments.Platform.U20201B772.Merchants.Interfaces.Rest.Resources;

/// <summary>
///     Account resource returned by the REST API.
/// </summary>
/// <param name="Id">The account id.</param>
/// <param name="BusinessName">The business name.</param>
/// <param name="TaxId">The tax identifier.</param>
/// <param name="CountryCode">The country code.</param>
/// <param name="AccountStatus">The account status (Verified or Suspended).</param>
/// <param name="TotalProcessedAmount">The total processed amount.</param>
/// <param name="Currency">The currency of the total processed amount.</param>
/// <param name="LastTransactionDate">The date of the last transaction, if any.</param>
/// <remarks>Merly Salon Puerta</remarks>
public record AccountResource(
    long Id,
    string BusinessName,
    string TaxId,
    string CountryCode,
    string AccountStatus,
    decimal TotalProcessedAmount,
    string Currency,
    DateTime? LastTransactionDate);