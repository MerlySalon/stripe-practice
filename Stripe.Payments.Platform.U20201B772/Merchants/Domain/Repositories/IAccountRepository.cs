using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U20201B772.Shared.Domain.Repositories;

namespace Stripe.Payments.Platform.U20201B772.Merchants.Domain.Repositories;

/// <summary>
///     Repository contract for the Account aggregate.
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public interface IAccountRepository : IBaseRepository<Account>
{
}