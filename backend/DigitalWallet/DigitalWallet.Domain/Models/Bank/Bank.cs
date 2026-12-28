
namespace DigitalWallet.Domain.Models.Bank
{
    public class Bank
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; } = default!;

        public IEnumerable<BankAccount> Accounts { get; set; }


        public static Bank Create(string name)
        {
            var bank = new Bank()
            {
                Id = Guid.NewGuid(),
                Name = name
            };
            return bank;
        }
    }
}
