namespace Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.ValueObjects;

/// <summary>
///     Value object that represents an amount of money in a currency.
/// </summary>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency code (for example USD).</param>
/// <remarks>Merly Salon Puerta</remarks>
public record Money(decimal Amount, string Currency)
{
    public Money() : this(0m, "USD")
    {
    }

    /// <summary>
    ///     Returns a new Money with the given amount added. Value objects are immutable.
    /// </summary>
    /// <param name="amount">The amount to add.</param>
    /// <returns>A new <see cref="Money" /> instance.</returns>
    public Money Add(decimal amount) => this with { Amount = Amount + amount };
}