using FastEndpoints;
using MediatR;
using Ordering.Api.Helpers;
using Ordering.Application.Features.GetUserOrders;
using Ordering.Application.Responses;

namespace Ordering.Api.Endpoints.GetUserOrders;

public sealed class GetUserOrdersEndpoint(ISender sender) : Endpoint<GetUserOrdersRequest, IReadOnlyList<UserOrderDto>>
{
    public override void Configure()
    {
        Get("/api/{version}/orders/{userName}");
        Version(1);
        AllowAnonymous();
        Tags("Orders");
        Summary(s =>
        {
            s.Summary = "Get orders for a user";
            s.Description = "Returns all orders associated with the specified user name.";
            s.Params["userName"] = "The user name whose orders should be retrieved.";
            s.Response<IReadOnlyList<UserOrderDto>>(StatusCodes.Status200OK, "The user's orders. An empty list is returned when no orders match.");
            s.Response<ProblemDetails>(StatusCodes.Status400BadRequest, "The user name is invalid.");
        });
    }

    public override async Task HandleAsync(GetUserOrdersRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetUserOrdersQuery(request.UserName), cancellationToken);
        if (result.IsFailure)
        {
            await ProblemDetailsWriter.WriteAsync(HttpContext, result.Error, cancellationToken);
            return;
        }

        await Send.OkAsync(result.Value, cancellationToken);
    }
}