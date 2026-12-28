using DigitalWallet.Application.Common.Dtos.Auth;
using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Result;
using DigitalWallet.Domain.Result.Errors;
using MediatR;

namespace DigitalWallet.Application.Features.Auth.Commands.Login
{
    internal class LoginCommandHandler(IIdentityService _identityService): IRequestHandler<LoginCommand, Result<AuthResponse>>
    {
        public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            
            var isValidCredentials = await _identityService.ValidateCredentialsAsync(request.Email, request.Password);
            if (!isValidCredentials)
                return Result<AuthResponse>.Failure(AuthErrors.InValidCredentials);
            return await _identityService.GetAuthResponseAsync(request.Email);
        }
    }
}
