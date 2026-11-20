using EyePay.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyePay.Data.Configurations
{
    public class POSConfiguration : IEntityTypeConfiguration<POS>
    {
        public void Configure(EntityTypeBuilder<POS> builder)
        {
            builder.HasKey(p => p.POSId);
            builder.Property(p => p.Location).IsRequired().HasMaxLength(50);
            builder.Property(p => p.Status).IsRequired();
            builder.Property(p => p.MerchantId).IsRequired(true);
            builder.HasOne(p => p.Merchant).WithMany(m => m.POSs).HasForeignKey(p => p.MerchantId).OnDelete(DeleteBehavior.Cascade);


        }
    }
}
