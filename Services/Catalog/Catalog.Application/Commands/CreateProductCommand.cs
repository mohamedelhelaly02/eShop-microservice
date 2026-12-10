namespace Catalog.Application.Commands;

using Catalog.Application.Responses;
using MediatR;

public sealed record CreateProductCommand(
    string Name,
    string Description,
    string Summary,
    decimal Price,
    string Image,
    BrandDto? Brand = null,
    TypeDto? Type = null
) : IRequest<ProductDto>;
