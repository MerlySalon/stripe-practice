using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.ValueObjects;
using Stripe.Payments.Platform.U20201B772.Shared.Domain.Model.Aggregates.Internal;

namespace Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.Aggregates;

/// <summary>
///     Account aggregate root of the Merchants bounded context.
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public partial class Account : AggregateRoot
{
    /// <summary>Default constructor required by EF Core.</summary>
    public Account()
    {
        BusinessName = string.Empty;
        TaxIdentity = new TaxIdentity();
        TotalProcessedPayment = new Money();
    }

    /// <summary>
    ///     Creates a new account. Used by the data seeding.
    /// </summary>
    /// <param name="id">The account id.</param>
    /// <param name="businessName">The business name.</param>
    /// <param name="taxId">The tax identifier.</param>
    /// <param name="countryCode">The country code.</param>
    /// <param name="accountStatus">The account status.</param>
    /// <param name="amount">The initial total processed amount.</param>
    /// <param name="currency">The currency of the total processed payment.</param>
    public Account(long id, string businessName, string taxId, string countryCode,
        EAccountStatus accountStatus, decimal amount, string currency)
    {
        Id = id;
        BusinessName = businessName;
        TaxIdentity = new TaxIdentity(taxId, countryCode);
        AccountStatus = accountStatus;
        TotalProcessedPayment = new Money(amount, currency);
    }

    public long Id { get; private set; }
    public string BusinessName { get; private set; }
    public TaxIdentity TaxIdentity { get; private set; }
    public EAccountStatus AccountStatus { get; private set; }
    public Money TotalProcessedPayment { get; private set; }
    public DateTime? LastTransactionDate { get; private set; }

    /// <summary>
    ///     State invariant: the account can process payments only when it is verified.
    /// </summary>
    /// <returns>True if AccountStatus is Verified; otherwise false.</returns>
    public bool IsProcessingAllowed()
    {
        return AccountStatus == EAccountStatus.Verified;
    }

    /// <summary>
    ///     Registers a processed payment: increments the total and updates the last transaction date.
    /// </summary>
    /// <param name="amount">The payment amount.</param>
    /// <param name="recordedAt">The date and time the payment was recorded.</param>
    public void RegisterProcessedPayment(decimal amount, DateTime recordedAt)
    {
        TotalProcessedPayment = TotalProcessedPayment.Add(amount);
        LastTransactionDate = recordedAt;
    }
}