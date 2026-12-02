namespace Domain.Products;

/// <summary>
/// Technical characteristics of a product. Owned by <see cref="Product"/>
/// and stored as a single jsonb column.
/// </summary>
public class ProductSpecs
{
    public string? Brand { get; private set; }
    public string? Model { get; private set; }
    public int? WarrantyMonths { get; private set; }
    public string? Color { get; private set; }

    private ProductSpecs()
    {
    }

    public static ProductSpecs New(string? brand, string? model, int? warrantyMonths, string? color)
        => new()
        {
            Brand = brand,
            Model = model,
            WarrantyMonths = warrantyMonths,
            Color = color
        };

    public static ProductSpecs Empty() => new();
}
