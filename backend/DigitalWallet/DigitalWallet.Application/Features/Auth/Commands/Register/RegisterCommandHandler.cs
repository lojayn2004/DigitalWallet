using DigitalWallet.Application.Common.Dtos.Auth;
using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Result;
using DigitalWallet.Domain.Result.Errors;
using MediatR;

namespace DigitalWallet.Application.Features.Auth.Commands.Register
{
    internal class RegisterCommandHandler (IIdentityService _identityService): IRequestHandler<RegisterCommand, Result<AuthResponse>>
    {
        public async Task<Result<AuthResponse>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            if (await _identityService.EmailExistsAsync(request.Email))
                return Result<AuthResponse>.Failure(AuthErrors.EmailAlreadyExists);

            var registerDto = new RegisterDto()
            {
                Name = request.Name,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Password = request.Password
            };

            var userResult = await _identityService.CreateUserAsync(registerDto);
            if (!userResult.IsSuccess)
              return Result<AuthResponse>.Failure(userResult.Error!);

            return await _identityService.GetAuthResponseAsync(userResult.Value!.Email);

            

        }
    }
}
