using DigitalWallet.Domain.Models.Bank;

namespace DigitalWallet.Domain.Models.User
{
    public  class ApplicationUser
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; }

        public IEnumerable<BankAccount> MyAccounts { get; private set; }


        public static ApplicationUser Create(string name)
        {
            var user = new ApplicationUser()
            {
                Id = Guid.NewGuid(),
                Name = name
            };
            return user;
        }
    }
}
