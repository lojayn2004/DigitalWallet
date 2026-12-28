using FluentValidation;

namespace DigitalWallet.Application.Features.BankAccounts.Commands.AddBankAccount
{
    public class AddBankAccountCommandValidator : AbstractValidator<AddBankAccountCommand>
    {
        public AddBankAccountCommandValidator()
        {
            RuleFor(command => command.UserId)
                .NotEmpty().WithMessage("User Id must be specified");

            RuleFor(command => command.BankId)
                .NotEmpty().WithMessage("Bank Id must be specified");

            RuleFor(command => command.initialBalance)
                .GreaterThanOrEqualTo(0).WithMessage("Initial balance must be zero or greater");

            RuleFor(command => command.currency)
                .NotEmpty().WithMessage("Currency must be specified")
                .Length(3).WithMessage("Currency must be exactly 3 characters");
        }
    }
}
