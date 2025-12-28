using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Micro.M1.Data.Entities.Configurations;

public class ProductOptionsConfigurations : IEntityTypeConfiguration<ProductOption>
{
    public void Configure(EntityTypeBuilder<ProductOption> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x=> x.Value).IsRequired().HasMaxLength(64);
        builder.Property(x=> x.Type).IsRequired().HasMaxLength(64);

        builder.HasMany(x => x.Products)
            .WithMany(x => x.Options);
        
        builder.HasIndex(x=> new {x.Type, x.Value}, "IX_Type_Value_Unique").IsUnique();
    }
}