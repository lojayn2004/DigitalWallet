using DigitalWallet.Application.Features.BankTransactions.Queries.GetMyTransactions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DigitalWallet.API.Controllers
{
    [ApiController]
    [Route("transactions")]
    public class TransactionsController(ISender _sender): ControllerBase
    {
        [HttpGet("me")]
        //[Authorize]
        public async Task<IActionResult> GetMyTransactions(CancellationToken ct)
        {
            //if(!Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out Guid userId))
            //{
            //    return BadRequest();

            //}

            Guid.TryParse("01a2bc15-766f-7b19-b725-14992fd9343b", out Guid userId);
            var query = new GetMyTransactionsQuery(userId);
            var result = await _sender.Send(query, ct);

            return Ok(result.Value);

        }
    }
}
