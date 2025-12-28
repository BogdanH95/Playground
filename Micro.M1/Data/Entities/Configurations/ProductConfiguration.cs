using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Micro.M1.Data.Entities.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product >
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
            
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(64);
        
        builder.Property(x => x.Price)
            .IsRequired()
            .HasPrecision(18,2);

        builder.HasMany(x => x.Options)
            .WithMany(x => x.Products);

        builder
            .HasIndex(x => x.Name, "IX_Name_Ascending")
            .IsUnique();
    }
}