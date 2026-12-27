using DigitalWallet.Domain.Models.Bank;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalWallet.Infrastructure.Data.Configurations
{
    public class BankAccountConfigurations : IEntityTypeConfiguration<BankAccount>
    {
       
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.HasKey(b => b.Id);

            builder.HasOne(b => b.Bank)
                .WithMany(b => b.Accounts)
                .HasForeignKey(b => b.BankId);

            builder.Property(b => b.Currency)
                .HasDefaultValue("EGY")
                .HasMaxLength(3);


        }
    }
}
