using FastEndpoints;
using MediatR;
using Ordering.Api.Helpers;
using Ordering.Application.Features.UpateOrder;

namespace Ordering.Api.Endpoints.UpdateOrder;

public sealed class UpdateOrderEndpoint(ISender sender) : Endpoint<UpdateOrderCommand>
{
    public override void Configure()
    {
        Put("/api/{version}/orders/{id:int}");
        Version(1);
        AllowAnonymous();
        Tags("Orders");
        Summary(s =>
        {
            s.Summary = "Update an order";
            s.Description = "Updates the order identified by the route ID using the supplied order details.";
            s.Params["id"] = "The unique identifier of the order to update.";
            s.Response(StatusCodes.Status204NoContent, "The order was updated successfully.");
            s.Response<ProblemDetails>(StatusCodes.Status400BadRequest, "The update request is invalid.");
            s.Response<ProblemDetails>(StatusCodes.Status404NotFound, "No order exists with the specified ID.");
        });
    }

    public override async Task HandleAsync(UpdateOrderCommand req, CancellationToken ct)
    {
        var result = await sender.Send(req, ct);
        if (result.IsFailure)
        {
            await ProblemDetailsWriter.WriteAsync(HttpContext, result.Error, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
