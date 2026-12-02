namespace Domain.Products;

public class ProductImage
{
    public ProductImageId Id { get; private set; }
    public ProductId ProductId { get; private set; }
    public string OriginalName { get; private set; }
    public string FilePath { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Product? Product { get; private set; }

    private ProductImage(
        ProductImageId id, ProductId productId, string originalName, string filePath, DateTime createdAt)
    {
        Id = id;
        ProductId = productId;
        OriginalName = originalName;
        FilePath = filePath;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Creates an image record. The file is stored at {productId}/{imageId}{extension}.
    /// </summary>
    public static ProductImage New(ProductImageId id, ProductId productId, string originalName)
    {
        var extension = Path.GetExtension(originalName).ToLowerInvariant();
        return new ProductImage(id, productId, originalName, $"{productId}/{id}{extension}", DateTime.UtcNow);
    }
}
