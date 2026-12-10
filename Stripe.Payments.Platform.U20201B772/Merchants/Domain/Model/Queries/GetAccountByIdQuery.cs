namespace Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.Queries;

/// <summary>
///     Query to get an account by its id.
/// </summary>
/// <param name="AccountId">The account id.</param>
/// <remarks>Merly Salon Puerta</remarks>
public record GetAccountByIdQuery(long AccountId);