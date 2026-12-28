using DigitalWallet.Domain.Result;
using DigitalWallet.Domain.Result.Errors;

namespace DigitalWallet.Domain.Models.Bank
{
    public class BankAccount
    {
        public Guid Id { get; private set; }

        public Guid BankId { get; private set; }

        public Bank Bank { get; private set; }


        // for simplicity bank account belongs to only one user 

        public Guid UserId { get; private set; }

        public decimal Balance { get; private set; }

        public string Currency { get; private set; } = default!;

        // later we could add created at 

        public static Result<BankAccount> Create(Guid bankId, Guid userId, decimal balance, string currency)
        {
            if (balance < 0)
                return Result<BankAccount>.Failure(AccountErrors.AccountBalanceGreaterThanZero);

            var newAccount = new BankAccount()
            {
                Id = Guid.NewGuid(),
                BankId = bankId,
                UserId = userId,
                Balance = balance,
                Currency = currency
            };

            return Result<BankAccount>.Success(newAccount);

        }

        public void UpdateBalance(decimal balance)
        {
            Balance = balance;

        }

        public void AddToBalance(decimal amount)
        {
            Balance += amount;
        }





    }
}
