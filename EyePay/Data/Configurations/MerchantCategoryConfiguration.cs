using EyePay.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyePay.Data.Configurations
{
    public class MerchantCategoryConfiguration : IEntityTypeConfiguration<MerchantCategory>
    {
        public void Configure(EntityTypeBuilder<MerchantCategory> builder)
        {
            builder.HasKey(mc => mc.Id);
            builder.Property(mc => mc.Name).IsRequired().HasMaxLength(50);
        }
    }
}
