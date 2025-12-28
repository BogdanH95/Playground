using Micro.M1.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Micro.M1.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductOption> ProductOptions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

    }

    // pass options to base DbContext

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSeeding(Seed);
        optionsBuilder.UseAsyncSeeding(SeedAsync);
    }

    private async Task SeedAsync(DbContext context, bool _, CancellationToken ct)
    {
        if (await context.Set<ProductOption>().AnyAsync(ct)
            || await context.Set<Product>().AnyAsync(ct))
        {
            return;
        }

        List<ProductOption> productOptions =
        [
            ProductOption.Create("Size", "S"),
            ProductOption.Create("Size", "M"),
            ProductOption.Create("Size", "L"),
            ProductOption.Create("Size", "XL"),
        ];
        await context.Set<ProductOption>().AddRangeAsync(productOptions, ct);
        await context.SaveChangesAsync(ct);

        await context.Set<Product>()
            .AddRangeAsync([
                Product.Create("BMW Shirt", 19.95m, productOptions),
                Product.Create("Tesla Cap", 29.95m),
                Product.Create("Running Shorts", 29.95m),
            ],ct);
        await context.SaveChangesAsync(ct);
    }

    private void Seed(DbContext context, bool _)
    {
        if (context.Set<ProductOption>().Any()
            || context.Set<Product>().Any())
        {
            return;
        }

        List<ProductOption> productOptions =
        [
            ProductOption.Create("Size", "S"),
            ProductOption.Create("Size", "M"),
            ProductOption.Create("Size", "L"),
            ProductOption.Create("Size", "XL"),
        ];
        context.Set<ProductOption>().AddRange(productOptions);
        context.SaveChanges();

        context.Set<Product>()
            .AddRange([
                Product.Create("BMW Shirt", 19.95m, productOptions),
                Product.Create("Tesla Cap", 29.95m),
                Product.Create("Running Shorts", 29.95m),
            ]);
        context.SaveChanges();
    }
}