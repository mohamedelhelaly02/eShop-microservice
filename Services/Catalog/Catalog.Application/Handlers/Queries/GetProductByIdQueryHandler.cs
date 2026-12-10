using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repository;
using MediatR;

namespace Catalog.Application.Handlers.Queries;

public sealed class GetProductByIdQueryHandler(
    IMapper mapper,
    IProductRepository productRepository) : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetProductAsync(request.Id ,cancellationToken);
        var productResponse = mapper.Map<ProductDto>(product);
        return productResponse;
    }
}
