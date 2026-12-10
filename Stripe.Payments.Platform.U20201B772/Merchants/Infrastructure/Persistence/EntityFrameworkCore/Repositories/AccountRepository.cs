using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Repositories;
using Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Stripe.Payments.Platform.U20201B772.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace Stripe.Payments.Platform.U20201B772.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>
///     EF Core repository for the Account aggregate.
/// </summary>
/// <param name="context">The database context.</param>
/// <remarks>Merly Salon Puerta</remarks>
public class AccountRepository(AppDbContext context) : BaseRepository<Account>(context), IAccountRepository
{
}