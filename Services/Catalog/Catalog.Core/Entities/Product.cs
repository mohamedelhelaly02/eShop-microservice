namespace Catalog.Core.Entities;

public sealed class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Image { get; set; } = string.Empty;
    public ProductBrand Brand { get; set; } = null!;
    public ProductType Type { get; set; } = null!;
}
