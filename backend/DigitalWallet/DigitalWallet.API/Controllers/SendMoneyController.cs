using DigitalWallet.Application.Common.Dtos.SendMoney;
using DigitalWallet.Application.Features.BankTransactions.Commands.SendMoneyCommand;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DigitalWallet.API.Controllers
{
    [ApiController]
    [Route("send")]
    public class SendMoneyController(ISender _sender): ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Send(SendMoneyDto sendDto, CancellationToken ct)
        {
            var command = new SendMoneyCommand(sendDto);
            var result = await _sender.Send(command, ct);
            return Ok(result);
        }
    }
}
