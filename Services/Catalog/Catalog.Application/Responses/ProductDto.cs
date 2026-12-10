namespace Catalog.Application.Responses;

public sealed record ProductDto(
    string Id,
    string Name,
    string Description,
    string Summary,
    decimal Price,
    string Image,
    BrandDto Brand,
    TypeDto Type
);
