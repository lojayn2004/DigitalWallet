using DigitalWallet.Application.Common.Dtos.SendMoney;
using FluentValidation;

namespace DigitalWallet.Application.Features.BankTransactions.Commands.SendMoneyCommand
{
    public class ReceiverAccountInfoDtoValidator : AbstractValidator<ReceiverAccountInfoDto>
    {
        public ReceiverAccountInfoDtoValidator()
        {
            RuleFor(r => r.AccountId)
                .NotEmpty().WithMessage("Receiver account Id must be specified");

            RuleFor(r => r.BeneficiaryName)
                .NotEmpty().WithMessage("Receiver name must be specified")
                .MaximumLength(100).WithMessage("Receiver name must not exceed 100 characters");
        }
    }
}
