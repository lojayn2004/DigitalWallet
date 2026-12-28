using DigitalWallet.Application.Features.BankTransactions.Queries.GetMyTransactions;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using MediatR;

namespace DigitalWallet.API.Controllers
{
    [ApiController]
    [Route("transactions")]
    public class TransactionsController(ISender _sender): APIBaseController
    {
        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetMyTransactions(CancellationToken ct)
        {
            if (!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out Guid userId))
            {
                return BadRequest();

            }
            var query = new GetMyTransactionsQuery(userId);
            var result = await _sender.Send(query, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error);


            return Ok(result.Value);

        }
    }
}
