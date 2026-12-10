using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repository;
using MediatR;

namespace Catalog.Application.Handlers.Queries;

public sealed class GetProductsByNameQueryHandler(
    IMapper mapper,
    IProductRepository productRepository) : IRequestHandler<GetProductsByNameQuery, IList<ProductDto>>
{
    public async Task<IList<ProductDto>> Handle(GetProductsByNameQuery request, CancellationToken cancellationToken)
    {
        var productsList = await productRepository.GetProductsByNameAsync(request.Name, cancellationToken);
        var productsResponseList = mapper.Map<IList<ProductDto>>(productsList);
        return productsResponseList;
    }
}

