using DigitalWallet.API.Dtos.BankAccount;
using DigitalWallet.Application.Features.BankAccounts.Commands.AddBankAccount;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;


namespace DigitalWallet.API.Controllers
{
    [ApiController]
    [Route("bank-accounts")]
    public class BankAccountController(ISender _sender): APIBaseController
    {
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateAccount(BankAccountDto accountDto, CancellationToken ct)
        {

            Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out Guid userId);
           
            var command = new AddBankAccountCommand(userId, accountDto.BankId, accountDto.InitialBalanace, accountDto.Currency);
            var result =  await _sender.Send(command, ct);
            if (!result.IsSuccess)
                return GetProblemResult(result.Error);


            return Ok(result.Value);

        }
    }
}
