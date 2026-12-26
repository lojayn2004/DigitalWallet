using DigitalWallet.Application.Contracts;
using DigitalWallet.Domain.Models.User;
using DigitalWallet.Domain.Result;
using MediatR;

namespace DigitalWallet.Application.Features.Auth.Commands.Register
{
    internal class RegisterCommandHandler (IUnitOfWork _unitOfWork): IRequestHandler<RegisterCommand, Result<RegisterCommandResult>>
    {
        public async Task<Result<RegisterCommandResult>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var usersRepo = _unitOfWork.GetRepository<ApplicationUser>();
            var user = ApplicationUser.Create(request.Name);

            usersRepo.Add(user);

            await _unitOfWork.SavaChangesAsync(cancellationToken);

            return Result<RegisterCommandResult>.Success(new RegisterCommandResult(user.Id));

        }
    }
}
