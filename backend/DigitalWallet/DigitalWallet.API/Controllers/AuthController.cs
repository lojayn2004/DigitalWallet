using DigitalWallet.API.Dtos.Auth;
using DigitalWallet.Application.Features.Auth.Commands.Register;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DigitalWallet.API.Controllers
{

    [ApiController]
    [Route("auth")]
    public class AuthController(ISender _sender): ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto registerDto, CancellationToken ct)
        {
            var command = new RegisterCommand(registerDto.Name);

            var result = await _sender.Send(command, ct);

            return Ok(result);

        }
    }
}
