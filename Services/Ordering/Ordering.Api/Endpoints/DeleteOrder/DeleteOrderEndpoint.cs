using FastEndpoints;
using MediatR;
using Ordering.Api.Helpers;
using Ordering.Application.Features.DeleteOrder;

namespace Ordering.Api.Endpoints.DeleteOrder;

public sealed class DeleteOrderEndpoint(ISender sender) : Endpoint<DeleteOrderRequest>
{
    public override void Configure()
    {
        Delete("/api/{version}/orders/{id:int}");
        Version(1);
        AllowAnonymous();
        Tags("Orders");
        Summary(s =>
        {
            s.Summary = "Delete an order";
            s.Description = "Deletes the order identified by the route ID.";
            s.Params["id"] = "The unique identifier of the order to delete.";
            s.Response(StatusCodes.Status204NoContent, "The order was deleted successfully.");
            s.Response<ProblemDetails>(StatusCodes.Status400BadRequest, "The order ID is invalid.");
            s.Response<ProblemDetails>(StatusCodes.Status404NotFound, "No order exists with the specified ID.");
        });
    }

    public override async Task HandleAsync(DeleteOrderRequest req, CancellationToken ct)
    {
        var result = await sender.Send(new DeleteOrderCommand(req.Id), ct);
        if (result.IsFailure)
        {
            await ProblemDetailsWriter.WriteAsync(HttpContext, result.Error, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
