using ApiTemplate.Application.Abstractions.Wallet;
using ApiTemplate.Application.Models.Wallet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ApiTemplate.Api.Controllers;

[ApiController]
[Route("api/v1/wallet")]
[Authorize]
public sealed class WalletController(IWalletService wallet) : ControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType<WalletBalanceResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<WalletBalanceResponse>> GetMyBalance(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        return Ok(await wallet.GetBalanceAsync(userId.Value, cancellationToken));
    }

    [HttpGet("me/transactions")]
    [ProducesResponseType<IReadOnlyList<TransactionResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TransactionResponse>>> GetMyTransactions(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var userId = GetUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return Ok(await wallet.GetTransactionsAsync(userId.Value, page, pageSize, cancellationToken));
    }

    private long? GetUserId() =>
        long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ? userId : null;
}
