using DigitalWallet.API.Dtos.BankAccount;
using DigitalWallet.Application.Features.BankAccounts.Commands.AddBankAccount;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace DigitalWallet.API.Controllers
{
    [ApiController]
    [Route("bank-accounts")]
    public class BankAccountController(ISender _sender): APIBaseController
    {
        [HttpPost]
        public async Task<IActionResult> CreateAccount(BankAccountDto accountDto, CancellationToken ct)
        {
            var command = new AddBankAccountCommand(accountDto.UserId, accountDto.BankId, accountDto.InitialBalanace, accountDto.Currency);
            var result =  await _sender.Send(command, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error);


            return Ok(result.Value);

        }
    }
}
