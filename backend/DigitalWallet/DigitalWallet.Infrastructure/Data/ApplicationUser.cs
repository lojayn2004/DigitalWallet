using DigitalWallet.Domain.Models.Bank;
using DigitalWallet.Domain.Result;
using Microsoft.AspNetCore.Identity;

namespace DigitalWallet.Infrastructure.Data
{
    public  class ApplicationUser: IdentityUser<Guid>
    {

        public string Name { get;  set; } = default!;

      
      
        public List<BankAccount> MyAccounts { get; private set; }


        public Result AddAccount(BankAccount account)
        {
            MyAccounts.Add(account);
            return Result.Success();
        }

    }
}
