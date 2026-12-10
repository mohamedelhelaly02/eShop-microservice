using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repository;
using MediatR;

namespace Catalog.Application.Handlers.Queries;

public sealed class GetProductsByBrandQueryHandler(
    IMapper mapper,
    IProductRepository productRepository) : IRequestHandler<GetProductsByBrandQuery, IList<ProductDto>>
{
    public async Task<IList<ProductDto>> Handle(GetProductsByBrandQuery request, CancellationToken cancellationToken)
    {
        var productsList = await productRepository.GetProductsByBrandAsync(request.Name, cancellationToken);
        var productsResponseList = mapper.Map<IList<ProductDto>>(productsList);
        return productsResponseList;
    }
}

