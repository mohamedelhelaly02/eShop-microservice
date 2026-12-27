using AutoMapper;
using MediatR;
using Ordering.Application.Common;
using Ordering.Application.Responses;
using Ordering.Core.Common;
using Ordering.Core.Repository;

namespace Ordering.Application.Features.GetPagedOrders;

public sealed class GetPagedOrdersHandler(
    IMapper mapper,
    IOrderRepository orderRepository) : IRequestHandler<GetPagedOrdersQuery, Result<PagedResult<UserOrderDto>>>
{
    public async Task<Result<PagedResult<UserOrderDto>>> Handle(GetPagedOrdersQuery request, CancellationToken cancellationToken)
    {
        var pagedResult = await orderRepository.GetPagedAsync(request.PageNumber, request.PageSize, cancellationToken);
        var mappedOrders = mapper.Map<IReadOnlyList<UserOrderDto>>(pagedResult.Data);
        return Result<PagedResult<UserOrderDto>>.Success(new PagedResult<UserOrderDto>
        {
            Data = mappedOrders,
            TotalCount = pagedResult.TotalCount,
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize
        });
    }
}