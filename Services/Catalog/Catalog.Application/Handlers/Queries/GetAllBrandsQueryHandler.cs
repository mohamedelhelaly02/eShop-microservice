using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Entities;
using Catalog.Core.Repository;
using MediatR;

namespace Catalog.Application.Handlers.Queries;

public sealed class GetAllBrandsQueryHandler(
    IMapper mapper,
    IBrandRepository brandRepository) : IRequestHandler<GetAllBrandsQuery, IList<BrandDto>>
{
    public async Task<IList<BrandDto>> Handle(GetAllBrandsQuery request, CancellationToken cancellationToken)
    {
        var brandList = await brandRepository.GetAllBrandsAsync(cancellationToken);
        var brandResponseList = mapper.Map<IList<BrandDto>>(brandList);
        return brandResponseList;
    }
}
