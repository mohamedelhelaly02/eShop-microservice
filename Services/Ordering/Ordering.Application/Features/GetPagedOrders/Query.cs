using MediatR;
using Ordering.Application.DTO;
using Ordering.Core.Common;

namespace Ordering.Application.Features.GetPagedOrders;

public sealed class GetPagedOrdersQuery(int pageNumber = 1, int pageSize = 10) : IRequest<PagedResult<UserOrderDto>>
{
    public int PageNumber { get; private set; } = pageNumber;
    public int PageSize { get; private set; } = pageSize;
}
