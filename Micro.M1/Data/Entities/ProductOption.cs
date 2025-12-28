namespace Micro.M1.Data.Entities;

public class ProductOption
{
    public Guid Id { get; set; }
    public required string Type { get; set; }
    public required string Value { get; set; }
    
    public IEnumerable<Product>? Products { get; set; }

    public static ProductOption Create(string type, string value)
    {
        return new ProductOption
        {
            Type = type,
            Value = value,
        };
    }
}