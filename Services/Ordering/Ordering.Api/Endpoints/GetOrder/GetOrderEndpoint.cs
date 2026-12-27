using FastEndpoints;
using MediatR;
using Ordering.Api.Helpers;
using Ordering.Application.Features.GetOrder;
using Ordering.Application.Responses;

namespace Ordering.Api.Endpoints.GetOrder;

public sealed class GetOrderEndpoint(ISender sender) : Endpoint<GetOrderRequest, UserOrderDto>
{
    public override void Configure()
    {
        Get("/api/{version}/orders/{id:int}");
        Version(1);
        AllowAnonymous();
        Tags("Orders");
        Summary(s =>
        {
            s.Summary = "Get an order by ID";
            s.Description = "Returns the order details for the specified order ID.";
            s.Params["id"] = "The unique identifier of the order to retrieve.";
            s.Response<UserOrderDto>(StatusCodes.Status200OK, "The requested order details.");
            s.Response<ProblemDetails>(StatusCodes.Status400BadRequest, "The order ID is invalid.");
            s.Response<ProblemDetails>(StatusCodes.Status404NotFound, "No order exists with the specified ID.");
        });
    }

    public override async Task HandleAsync(GetOrderRequest request, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetOrderQuery(request.Id), cancellationToken);
        if (result.IsFailure)
        {
            await ProblemDetailsWriter.WriteAsync(HttpContext, result.Error, cancellationToken);
            return;
        }

        await Send.OkAsync(result.Value, cancellationToken);
    }
}