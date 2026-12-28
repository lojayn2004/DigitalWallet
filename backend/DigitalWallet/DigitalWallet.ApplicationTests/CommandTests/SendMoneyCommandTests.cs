using DigitalWallet.Application.Common.Dtos.SendMoney;
using DigitalWallet.Application.Contracts;
using DigitalWallet.Application.Features.BankTransactions.Commands.SendMoneyCommand;
using DigitalWallet.Domain.Models.Bank;
using DigitalWallet.Domain.Result;
using DigitalWallet.Domain.Result.Errors;
using FluentAssertions;
using MediatR;
using Moq;
using System.Xml.Linq;

namespace DigitalWallet.ApplicationTests.CommandTests
{
    public class SendMoneyCommandTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly Mock<IGenericRepository<BankAccount>> _accounts = new();
        private readonly Mock<IBankSender> _bankSender = new();
        private readonly IRequestHandler<SendMoneyCommand, Result> _handler;

        public SendMoneyCommandTests()
        {
            _unitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<BankAccount>())
                .Returns(_accounts.Object);
            _bankSender.Setup(bankSender => bankSender.SendMoney(It.IsAny<XElement>()))
                .ReturnsAsync(false);

            _handler = new SendMoneyCommandHandler(_unitOfWork.Object, _bankSender.Object);
        }

        [Fact]
        public async Task SendMoney_WhenSenderAccountIsNotFound_ReturnsNotFound()
        {
            var senderId = Guid.NewGuid();
            var receiverId = Guid.NewGuid();
            _accounts.Setup(repository => repository.GetByIdAsync(senderId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((BankAccount?)null);

            var result = await _handler.Handle(CreateCommand(senderId, receiverId, 5m, "USD"), CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(AccountErrors.NotFound);
        }

        [Fact]
        public async Task SendMoney_WhenReceiverAccountIsNotFound_ReturnsNotFound()
        {
            var sender = CreateAccount(10m, "USD");
            var receiverId = Guid.NewGuid();
            _accounts.Setup(repository => repository.GetByIdAsync(sender.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(sender);
            _accounts.Setup(repository => repository.GetByIdAsync(receiverId, It.IsAny<CancellationToken>()))
                .ReturnsAsync((BankAccount?)null);

            var result = await _handler.Handle(CreateCommand(sender.Id, receiverId, 5m, "USD"), CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(AccountErrors.NotFound);
        }

        [Fact]
        public async Task SendMoney_WhenCurrenciesDoNotMatch_ReturnsCurrencyMismatch()
        {
            var sender = CreateAccount(10m, "USD");
            var receiver = CreateAccount(10m, "EUR");
            _accounts.Setup(repository => repository.GetByIdAsync(sender.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(sender);
            _accounts.Setup(repository => repository.GetByIdAsync(receiver.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(receiver);

            var result = await _handler.Handle(CreateCommand(sender.Id, receiver.Id, 5m, "USD"), CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(MoneyTransactionErrors.CurrencyMisMatch);
        }

        [Fact]
        public async Task SendMoney_WhenSenderBalanceIsLessThanPrice_ReturnsInsufficientBalance()
        {
            var sender = CreateAccount(5m, "USD");
            var receiver = CreateAccount(4m, "USD");
            _accounts.Setup(repository => repository.GetByIdAsync(sender.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(sender);
            _accounts.Setup(repository => repository.GetByIdAsync(receiver.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(receiver);

            var result = await _handler.Handle(CreateCommand(sender.Id, receiver.Id, 8m, "USD"), CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(MoneyTransactionErrors.InSufficientBalance);
        }

        private static BankAccount CreateAccount(decimal balance, string currency) =>
            BankAccount.Create(Guid.NewGuid(), Guid.NewGuid(), balance, currency).Value!;

        private static SendMoneyCommand CreateCommand(Guid senderId, Guid receiverId, decimal price, string currency) =>
            new(new SendMoneyDto
            {
                SenderAccountId = senderId,
                Receiver = new ReceiverAccountInfoDto
                {
                    AccountId = receiverId,
                    BeneficiaryName = "Test receiver",
                    BankCode = "TEST"
                },
                Price = price,
                Currency = currency,
                Notes = new(),
                PaymentType = 99,
                ChargeDetails = "SHA"
            });
    }
}
