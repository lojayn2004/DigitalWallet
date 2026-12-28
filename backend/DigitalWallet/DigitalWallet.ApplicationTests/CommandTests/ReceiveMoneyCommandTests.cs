using DigitalWallet.Application.Contracts;
using DigitalWallet.Application.Features.BankTransactions.Commands.RecieveMoneyCommand;
using DigitalWallet.Domain.Models.Bank;
using DigitalWallet.Domain.Result.Errors;
using FluentAssertions;
using Moq;

namespace DigitalWallet.ApplicationTests.CommandTests
{
    public class ReceiveMoneyCommandTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWork = new();

        private readonly Mock<IJobSchedular> _jobSchedular = new();

        private readonly Mock<IGenericRepository<BankAccount>> _bankAccounts = new();

        private readonly ReceiveMoneyCommandHandler _handler;

        public ReceiveMoneyCommandTests()
        {
            _unitOfWork.Setup(u => u.GetRepository<BankAccount>()).Returns(_bankAccounts.Object);


            _handler = new(_unitOfWork.Object, _jobSchedular.Object);

        }


        [Fact]
        public async Task ReceiveMoney_WhenAccountNotFound_ReturnsFaliure()
        {
            var accountId = Guid.NewGuid();
            var command = new ReceiveMoneyCommand(Guid.NewGuid()
                , accountId,
                "156,50//202506159000001//20250615",
                "acme");

            _bankAccounts.Setup(repository => repository.GetByIdAsync(accountId, It.IsAny<CancellationToken>())).
                        ReturnsAsync((BankAccount?)null);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.Error.Should().Be(AccountErrors.NotFound);



        }



        [Fact]
        public async Task ReceiveMoney_WhenAccountFound_ReturnsSuccess()
        {

            var bankAccount = BankAccount.Create(Guid.NewGuid(), Guid.NewGuid(), 10.10m, "EGY").Value;
            var command = new ReceiveMoneyCommand(
                Guid.NewGuid(),
                bankAccount.Id,
                "156,50//202506159000001//20250615",
                "acme");

            _bankAccounts.Setup(repository => repository.GetByIdAsync(bankAccount.Id, 
                It.IsAny<CancellationToken>())).ReturnsAsync(bankAccount);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            

        }

    }
}


