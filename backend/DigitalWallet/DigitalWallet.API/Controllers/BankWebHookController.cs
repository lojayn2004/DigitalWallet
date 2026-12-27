using DigitalWallet.Application.Features.BankTransactions.Commands.RecieveMoneyCommand;
using DigitalWallet.API.Dtos.BankAccount;
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace DigitalWallet.API.Controllers
{
    [ApiController]
    [Route("/webhook")]
    public class BankWebHookController(ISender _sender): ControllerBase
    {
        [HttpPost("/acme")]
        public async Task<IActionResult> ReceiveMoneyAcmeBank(ReceiveMoneyDto recieveDto, CancellationToken ct)
        {
            // must include here webhook signature verification (depends on provider)
            var command = new ReceiveMoneyCommand(recieveDto.AccountId, recieveDto.data, "acme");
            var result = await _sender.Send(command, ct);

            return Ok(result);
        }


        [HttpPost("/pay-tech")]
        public async  Task<IActionResult> ReceiveMoneyPayTechBank(ReceiveMoneyDto recieveDto, CancellationToken ct)
        {
            // must include here webhook signature verification (depends on provider)
            var command = new ReceiveMoneyCommand(recieveDto.AccountId, recieveDto.data, "pay-tech");
            var result = await _sender.Send(command, ct);

            return Ok(result);

        }




     }
}
