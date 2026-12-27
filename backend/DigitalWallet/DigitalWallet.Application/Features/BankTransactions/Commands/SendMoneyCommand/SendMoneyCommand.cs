using DigitalWallet.Application.Common.Dtos.SendMoney;
using DigitalWallet.Domain.Result;
using MediatR;

namespace DigitalWallet.Application.Features.BankTransactions.Commands.SendMoneyCommand
{
    public record SendMoneyCommand(SendMoneyDto sendDto): IRequest<Result>
    {
    }
}
