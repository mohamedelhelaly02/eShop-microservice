using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repository;
using MediatR;

namespace Catalog.Application.Handlers.Queries;

public sealed class GetAllProductsQueryHandler(
    IMapper mapper,
    IProductRepository productRepository) : IRequestHandler<GetAllProductsQuery, IList<ProductDto>>
{
    public async Task<IList<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var productList = await productRepository.GetAllProductsAsync(cancellationToken);
        var productResponseList = mapper.Map<IList<ProductDto>>(productList);
        return productResponseList;
    }
}
