using DigitalWallet.Application.Common.Dtos.SendMoney;
using FluentValidation;

namespace DigitalWallet.Application.Features.BankTransactions.Commands.SendMoneyCommand
{
    public class SendMoneyCommandValidator : AbstractValidator<SendMoneyCommand>
    {
        public SendMoneyCommandValidator()
        {
            
           
            RuleFor(c => c.sendDto.SenderAccountId)
                .NotEmpty().WithMessage("Sender account Id must be specified");

            RuleFor(c => c.sendDto.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero");

            RuleFor(c => c.sendDto.Currency)
                .NotEmpty().WithMessage("Currency must be specified")
                .Length(3).WithMessage("Currency must be exactly 3 characters");

            RuleFor(c => c.sendDto.Receiver)
                .NotNull().WithMessage("Receiver information must be specified")
                .SetValidator(new ReceiverAccountInfoDtoValidator());


            RuleFor(c => c.sendDto.PaymentType)
                .NotEmpty().WithMessage("Payment type must be specified");
            RuleFor(c => c.sendDto.ChargeDetails)
                .NotEmpty().WithMessage("Charge details must be specified");
        }
    }

}