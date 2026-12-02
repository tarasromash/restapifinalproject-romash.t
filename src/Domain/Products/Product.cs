using Domain.Categories;

namespace Domain.Products;

public class Product
{
    private readonly List<ProductCategory> _categories = [];
    private readonly List<ProductImage> _images = [];

    public ProductId Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public ProductSpecs Specs { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    public IReadOnlyCollection<ProductCategory> Categories => _categories;
    public IReadOnlyCollection<ProductImage> Images => _images;

    // Owned Specs cannot be bound through a constructor, so it is set after construction.
    private Product(ProductId id, string title, string description, decimal price, DateTime createdAt)
    {
        Id = id;
        Title = title;
        Description = description;
        Price = price;
        Specs = ProductSpecs.Empty();
        CreatedAt = createdAt;
    }

    public static Product New(
        ProductId id,
        string title,
        string description,
        decimal price,
        ProductSpecs specs,
        IEnumerable<CategoryId> categoryIds)
    {
        var product = new Product(id, title, description, price, DateTime.UtcNow) { Specs = specs };
        product._categories.AddRange(categoryIds.Distinct().Select(c => ProductCategory.New(c, id)));
        return product;
    }

    public void UpdateDetails(string title, string description, decimal price, ProductSpecs specs)
    {
        Title = title;
        Description = description;
        Price = price;
        Specs = specs;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Re-syncs category links: links that are no longer requested are removed,
    /// newly requested ones are added, unchanged links are kept.
    /// </summary>
    public void SyncCategories(IEnumerable<CategoryId> categoryIds)
    {
        var requested = categoryIds.ToHashSet();

        _categories.RemoveAll(link => !requested.Contains(link.CategoryId));

        var existing = _categories.Select(link => link.CategoryId).ToHashSet();
        _categories.AddRange(requested
            .Where(categoryId => !existing.Contains(categoryId))
            .Select(categoryId => ProductCategory.New(categoryId, Id)));

        UpdatedAt = DateTime.UtcNow;
    }
}
