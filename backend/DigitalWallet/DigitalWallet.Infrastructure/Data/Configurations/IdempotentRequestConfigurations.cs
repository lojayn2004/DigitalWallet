using DigitalWallet.Infrastructure.Implementations.Idempotency;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DigitalWallet.Infrastructure.Data.Configurations
{
    internal class IdempotentRequestConfigurations : IEntityTypeConfiguration<IdempotentRequest>
    {
        public void Configure(EntityTypeBuilder<IdempotentRequest> builder)
        {
            builder.HasKey(ir => ir.Id);

            builder.Property(ir => ir.Name).IsRequired();

            builder.ToTable("idempotent_request");



        }
    }
}
