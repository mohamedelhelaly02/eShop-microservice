using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repository;
using Catalog.Core.Specs;
using MediatR;

namespace Catalog.Application.Handlers.Queries;

public sealed class GetAllProductsQueryHandler(
    IMapper mapper,
    IProductRepository productRepository) : IRequestHandler<GetAllProductsQuery, PagedResponse<ProductDto>>
{
    public async Task<PagedResponse<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var productList = await productRepository.GetAllProductsAsync(request.CatalogQueryFilter, cancellationToken);
        var productResponseList = mapper.Map<IReadOnlyList<ProductDto>>(productList);
        var totalRecords = await productRepository.GetTotalRecordsAsync(request.CatalogQueryFilter);

        return new PagedResponse<ProductDto>
        {
            Data = productResponseList,
            Meta = new()
            {
                PageNumber = request.CatalogQueryFilter.PageNumber,
                PageSize = request.CatalogQueryFilter.PageSize,
                Count = totalRecords,
                TotalPages = (int)Math.Ceiling(totalRecords / (double)request.CatalogQueryFilter.PageSize)
            }
        };
    }
}
