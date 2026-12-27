using FastEndpoints;
using MediatR;
using Ordering.Api.Helpers;
using Ordering.Application.Features.GetPagedOrders;
using Ordering.Application.Responses;
using Ordering.Core.Common;

namespace Ordering.Api.Endpoints.GetPagedOrders;

public sealed class GetPagedOrdersEndpoint(ISender sender) : Endpoint<GetPagedOrdersRequest, PagedResult<UserOrderDto>>
{
    public override void Configure()
    {
        Get("/api/{version}/orders");
        Version(1);
        AllowAnonymous();
        Tags("Orders");
        Summary(s =>
        {
            s.Summary = "Get orders using pagination";
            s.Description = "Returns a page of orders with the requested page number and page size.";
            s.RequestParam(x => x.PageNumber, "The 1-based page number to retrieve.");
            s.RequestParam(x => x.PageSize, "The number of orders to include on each page.");
            s.Response<PagedResult<UserOrderDto>>(StatusCodes.Status200OK, "The requested page of orders and pagination details.");
            s.Response<ProblemDetails>(StatusCodes.Status400BadRequest, "The pagination request is invalid.");
        });
    }

    public override async Task HandleAsync(GetPagedOrdersRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new GetPagedOrdersQuery(request.PageNumber, request.PageSize),
            cancellationToken);

        if (result.IsFailure)
        {
            await ProblemDetailsWriter.WriteAsync(HttpContext, result.Error, cancellationToken);
            return;
        }

        await Send.OkAsync(result.Value, cancellationToken);
    }
}
