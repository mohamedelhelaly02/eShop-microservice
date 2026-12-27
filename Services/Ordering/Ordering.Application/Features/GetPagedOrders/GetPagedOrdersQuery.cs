using MediatR;
using Ordering.Application.Common;
using Ordering.Core.Common;

namespace Ordering.Application.Features.GetPagedOrders;

public sealed record GetPagedOrdersQuery(int PageNumber = 1, int PageSize = 10) : IRequest<Result<PagedResult<Responses.UserOrderDto>>>;
