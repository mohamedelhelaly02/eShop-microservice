using AutoMapper;
using Catalog.Application.Commands;
using Catalog.Core.Entities;
using Catalog.Core.Repository;
using MediatR;

namespace Catalog.Application.Handlers.Commands;

public sealed class UpdateProductCommandHandler(
    IMapper mapper,
    IProductRepository productRepository) : IRequestHandler<UpdateProductCommand, bool>
{
    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Id = request.Id,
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

        return await productRepository.UpdateProductAsync(product);
    }
}
