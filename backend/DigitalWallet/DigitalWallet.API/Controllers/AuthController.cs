using DigitalWallet.API.Dtos.Auth;
using DigitalWallet.Application.Features.Auth.Commands.Login;
using DigitalWallet.Application.Features.Auth.Commands.Register;
using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace DigitalWallet.API.Controllers
{

    [ApiController]
    [Route("auth")]
    public class AuthController(ISender _sender): ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto, CancellationToken ct)
        {
            var command = new RegisterCommand(registerDto.Email, registerDto.Name, 
                registerDto.PhoneNumber, registerDto.Password);

            var result = await _sender.Send(command, ct);

            return Ok(result);

        }



        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto, CancellationToken ct)
        {
            var command = new LoginCommand(loginDto.Email, loginDto.Password);

            var result = await _sender.Send(command, ct);

            return Ok(result);

        }
    }
}
