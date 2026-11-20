using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EyePay.Data.Entities;

namespace EyePay.Data.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Amount).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(t => t.TransactionStatus).IsRequired();
            builder.Property(t => t.TimeStamp).IsRequired();

            builder.Property(t => t.AccountIdFrom).IsRequired(false);
            builder.HasOne(t => t.AccountFrom).WithMany(a => a.TransactionsFrom).HasForeignKey(t => t.AccountIdFrom).OnDelete(DeleteBehavior.Cascade);

            builder.Property(t => t.AccountIdTo).IsRequired(false);
            builder.HasOne(t => t.AccountTo).WithMany(a => a.TransactionsTo).HasForeignKey(t => t.AccountIdTo).OnDelete(DeleteBehavior.Cascade);

            builder.Property(t => t.POSId).IsRequired(false);
            builder.HasOne(t => t.POS).WithMany(p => p.Transactions).HasForeignKey(t => t.POSId).OnDelete(DeleteBehavior.Cascade);

            builder.Property(t => t.IdempotencyKey).IsRequired();

        }
    }
}
