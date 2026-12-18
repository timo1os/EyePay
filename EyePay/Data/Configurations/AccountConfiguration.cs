using EyePay.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyePay.Data.Configurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.AccountStatus).IsRequired();
            builder.Property(a => a.Balance).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(a => a.DailyTransactionLimit).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(a => a.SingleTransactionLimit).IsRequired().HasColumnType("decimal(18,2)");

            builder.Property(a => a.CustomerId).IsRequired(false);
            builder.Property(a => a.MerchantId).IsRequired(false);

            builder.HasOne(a => a.Customer).WithMany(c => c.Accounts).HasForeignKey(a => a.CustomerId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(a => a.Merchant).WithMany(m => m.Accounts).HasForeignKey(a => a.MerchantId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
