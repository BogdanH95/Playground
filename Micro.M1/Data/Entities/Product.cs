namespace Micro.M1.Data.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public required string Name { get; set; }
    public required decimal Price { get; set; }
    public IEnumerable<ProductOption> Options { get; set; } = [];

    public static Product Create(string name, decimal price, IEnumerable<ProductOption>? options = null)
    {
        return new Product
        {
            Name = name,
            Price = price,
            Options = options
        };
    }
}