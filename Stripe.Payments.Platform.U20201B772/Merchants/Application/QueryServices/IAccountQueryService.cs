using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.Queries;

namespace Stripe.Payments.Platform.U20201B772.Merchants.Application.QueryServices;

/// <summary>
///     Query service contract for accounts (CQRS read side).
/// </summary>
/// <remarks>Merly Salon Puerta</remarks>
public interface IAccountQueryService
{
    /// <summary>Handles the get all accounts query.</summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>All the accounts.</returns>
    Task<IEnumerable<Account>> Handle(GetAllAccountsQuery query, CancellationToken cancellationToken);

    /// <summary>Handles the get account by id query.</summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account if found; otherwise null.</returns>
    Task<Account?> Handle(GetAccountByIdQuery query, CancellationToken cancellationToken);
}