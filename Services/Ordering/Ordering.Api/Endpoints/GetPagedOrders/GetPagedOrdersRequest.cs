namespace Ordering.Api.Endpoints.GetPagedOrders;

public sealed class GetPagedOrdersRequest
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}