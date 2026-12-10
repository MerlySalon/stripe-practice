using Stripe.Payments.Platform.U20201B772.Merchants.Application.QueryServices;
using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.Queries;
using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Repositories;

namespace Stripe.Payments.Platform.U20201B772.Merchants.Application.Internal.QueryServices;

/// <summary>
///     Query service implementation for accounts.
/// </summary>
/// <param name="accountRepository">The account repository.</param>
/// <remarks>Merly Salon Puerta</remarks>
public class AccountQueryService(IAccountRepository accountRepository) : IAccountQueryService
{
    /// <inheritdoc />
    public async Task<IEnumerable<Account>> Handle(GetAllAccountsQuery query, CancellationToken cancellationToken)
    {
        return await accountRepository.ListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Account?> Handle(GetAccountByIdQuery query, CancellationToken cancellationToken)
    {
        return await accountRepository.FindByIdAsync(query.AccountId, cancellationToken);
    }
}