using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repository;
using MediatR;

namespace Catalog.Application.Handlers.Queries;

public sealed class GetAllTypesQueryHandler(
    IMapper mapper,
    ITypeRepository typeRepository) : IRequestHandler<GetAllTypesQuery, IList<TypeDto>>
{
    public async Task<IList<TypeDto>> Handle(GetAllTypesQuery request, CancellationToken cancellationToken)
    {
        var typeList = await typeRepository.GetAllTypesAsync(cancellationToken);
        var typeResponseList = mapper.Map<IList<TypeDto>>(typeList);
        return typeResponseList;
    }
}
