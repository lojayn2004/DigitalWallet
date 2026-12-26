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

        // later we could add created at 

        public static BankAccount Create(Guid bankId, Guid userId, decimal balance)
        {
            var newAccount = new BankAccount()
            {
                Id = Guid.NewGuid(),
                BankId = bankId,
                UserId  = userId,
                Balance = balance
            };

            return newAccount;

        }

      



    }
}
