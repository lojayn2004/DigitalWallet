using DigitalWallet.Domain.Models.Bank;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalWallet.Infrastructure.Data.Configurations
{
    public class BankAccountConfigurations : IEntityTypeConfiguration<BankAccount>
    {
       

        //// for simplicity bank account belongs to only one user 

        //public Guid UserId { get; private set; }

        //public decimal Balance { get; private set; }

        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.HasKey(b => b.Id);

            builder.HasOne(b => b.Bank)
                .WithMany(b => b.Accounts)
                .HasForeignKey(b => b.BankId);


        }
    }
}
