using Micro.M1.Data.Entities;

namespace Micro.M1.Data.Repository;

public class ProductOptionsRepository(AppDbContext dbContext)
{
    public ProductOption GetOrCreate(string type, string value, CancellationToken ct = default)
    {
        var productOption = dbContext.ProductOptions.FirstOrDefault(x => x.Type == type && x.Value == value);
        
        if (productOption != null) return productOption;
        
        var entry = dbContext.ProductOptions.Add(new ProductOption { Type = type, Value = value });
        dbContext.SaveChangesAsync(ct);

        return entry.Entity;
    }
}