using AutoMapper;
using Catalog.Application.Commands;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using Catalog.Core.Repository;
using MediatR;

namespace Catalog.Application.Handlers.Commands;

public sealed class CreateProductCommandHandler(
    IMapper mapper,
    IProductRepository productRepository) : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Summary = request.Summary,
            Price = request.Price,
            Image = request.Image,
            Brand = request.Brand is null
                ? new ProductBrand()
                : mapper.Map<ProductBrand>(request.Brand),
            Type = request.Type is null
                ? new ProductType()
                : mapper.Map<ProductType>(request.Type)
        };

        var createdProduct = await productRepository.CreateProductAsync(product);
        return mapper.Map<ProductDto>(createdProduct);
    }
}
