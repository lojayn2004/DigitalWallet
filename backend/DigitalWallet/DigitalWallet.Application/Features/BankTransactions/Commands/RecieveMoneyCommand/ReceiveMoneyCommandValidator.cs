using FluentValidation;


namespace DigitalWallet.Application.Features.BankTransactions.Commands.RecieveMoneyCommand
{
    public class ReceiveMoneyCommandValidator: AbstractValidator<ReceiveMoneyCommand>
    {
        

        public ReceiveMoneyCommandValidator()
        {
            RuleFor(c => c.RequestId).NotEmpty().WithMessage("X-Idempotency-Hedaer must be specified");


            RuleFor(c => c.AccountId).NotEmpty().WithMessage("Account Id Must be Specified");

            RuleFor(c => c.data).NotEmpty().WithMessage("Receive Transaction Data Must be not empty");



        }



    }
}
