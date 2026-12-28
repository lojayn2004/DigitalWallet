using DigitalWallet.Application.Features.BankTransactions.Commands.RecieveMoneyCommand;
using DigitalWallet.API.Dtos.BankAccount;
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace DigitalWallet.API.Controllers
{
    [ApiController]
    [Route("/webhook")]
    public class BankWebHookController(ISender _sender): APIBaseController
    {
        [HttpPost("/acme")]
        public async Task<IActionResult> ReceiveMoneyAcmeBank(ReceiveMoneyDto recieveDto,
            [FromHeader(Name = "X-Idempotency-key")] string requestId, CancellationToken ct)
        {
            // must include here webhook signature verification (depends on provider)
            if (!Guid.TryParse(requestId, out Guid parsedRequestId))
            {
                return BadRequest(new { error = "Must Inlcude X-Idempotency-key Header" });
            }
            var command = new ReceiveMoneyCommand(parsedRequestId, recieveDto.AccountId, recieveDto.data, "acme");
            var result = await _sender.Send(command, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error);


            return Ok(new {success = true});
        }


        [HttpPost("/pay-tech")]
        public async  Task<IActionResult> ReceiveMoneyPayTechBank(ReceiveMoneyDto recieveDto,
             [FromHeader(Name = "X-Idempotency-key")]  string requestId, CancellationToken ct)
        {
            // must include here webhook signature verification (depends on provider)
            if (!Guid.TryParse(requestId, out Guid parsedRequestId))
            {
                return BadRequest(new {error="Must Inlcude X-Idempotency-key Header"});
            }
            
            var command = new ReceiveMoneyCommand(parsedRequestId, recieveDto.AccountId, recieveDto.data, "pay-tech");
            var result = await _sender.Send(command, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error);


            return Ok(new { success = true });

        }




     }
}
