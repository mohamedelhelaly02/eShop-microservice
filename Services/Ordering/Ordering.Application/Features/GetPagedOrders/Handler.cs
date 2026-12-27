using AutoMapper;
using MediatR;
using Ordering.Application.DTO;
using Ordering.Core.Common;
using Ordering.Core.Repository;

namespace Ordering.Application.Features.GetPagedOrders;

public sealed class GetPagedOrdersQueryHandler(
    IMapper mapper,
    IOrderRepository orderRepository) : IRequestHandler<GetPagedOrdersQuery, PagedResult<UserOrderDto>>
{
    public async Task<PagedResult<UserOrderDto>> Handle(GetPagedOrdersQuery request, CancellationToken cancellationToken)
    {
        var pagedResult = await orderRepository.GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);
        var mappedOrders = mapper.Map<IReadOnlyList<UserOrderDto>>(pagedResult.Data);
        return new PagedResult<UserOrderDto>
        {
            Data = mappedOrders,
            TotalCount = pagedResult.TotalCount,
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize
        };
    }
}
