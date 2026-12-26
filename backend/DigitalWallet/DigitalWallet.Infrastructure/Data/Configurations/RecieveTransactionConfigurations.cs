using DigitalWallet.Domain.Models.Bank;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace DigitalWallet.Infrastructure.Data.Configurations
{
    internal class RecieveTransactionConfigurations : IEntityTypeConfiguration<ReceiveTransaction>
    {
        public void Configure(EntityTypeBuilder<ReceiveTransaction> builder)
        {
            builder.HasKey(b => b.Id);

            builder.HasOne(b => b.Account)
                .WithMany()
                .HasForeignKey(b => b.AccountId);

            builder.Property(b => b.ReferenceCode)
                .HasMaxLength(600)
                .IsRequired();


            //builder.ComplexProperty(b => b.ExtraInfo, b => b.ToJson());
            builder.Property(e => e.ExtraInfo)
              .HasColumnType("jsonb");

            builder.ToTable(t => t.HasCheckConstraint("Recieve_Amount_Greater_than_zero", "\"Amount\" >= 0"));



        }
    }
}
