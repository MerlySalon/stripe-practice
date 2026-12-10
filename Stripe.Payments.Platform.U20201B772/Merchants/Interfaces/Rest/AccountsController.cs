using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Stripe.Payments.Platform.U20201B772.Merchants.Application.QueryServices;
using Stripe.Payments.Platform.U20201B772.Merchants.Domain.Model.Queries;
using Stripe.Payments.Platform.U20201B772.Merchants.Interfaces.Rest.Resources;
using Stripe.Payments.Platform.U20201B772.Merchants.Interfaces.Rest.Transform;

namespace Stripe.Payments.Platform.U20201B772.Merchants.Interfaces.Rest;

/// <summary>
///     REST controller for merchant accounts.
/// </summary>
/// <param name="accountQueryService">The account query service.</param>
/// <remarks>Merly Salon Puerta</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Accounts")]
public class AccountsController(IAccountQueryService accountQueryService) : ControllerBase
{
    /// <summary>
    ///     Gets all the accounts currently stored.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list of accounts.</returns>
    [HttpGet]
    [EndpointSummary("Get all accounts")]
    [EndpointDescription("Returns all the merchant accounts currently stored, without audit attributes.")]
    [ProducesResponseType(typeof(IEnumerable<AccountResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllAccounts(CancellationToken cancellationToken)
    {
        var accounts = await accountQueryService.Handle(new GetAllAccountsQuery(), cancellationToken);
        var resources = accounts.Select(AccountResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(resources);
    }
}