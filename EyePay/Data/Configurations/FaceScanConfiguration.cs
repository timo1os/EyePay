using EyePay.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EyePay.Data.Configurations
{
    public class FaceScanConfiguration : IEntityTypeConfiguration<FaceScan>
    {
        public void Configure(EntityTypeBuilder<FaceScan> builder)
        {
            builder.HasKey(fs => fs.Id);
            builder.Property(fs => fs.FaceData).IsRequired();
            builder.Property(fs => fs.DateCreated).IsRequired();
            builder.Property(fs => fs.ModelVersion).IsRequired().HasMaxLength(20);
            builder.HasOne(fs => fs.Customer).WithMany(c => c.FaceScans).HasForeignKey(fs => fs.CustomerId).OnDelete(DeleteBehavior.Cascade);

            //Face scan vector
            builder.Property(fs => fs.FaceData).HasColumnType("vector(512)");
            builder.HasIndex(fs => fs.FaceData).HasMethod("hnsw").HasOperators("vector_cosine_ops"); //Nearest search navigation index for vector similarity search using cosine distance
        }
    }
}
