using FastEndpoints;
using MediatR;
using Ordering.Api.Helpers;
using Ordering.Application.Features.CheckoutV2;

namespace Ordering.Api.Endpoints.CheckoutV2;

public sealed class CheckoutV2Endpoint(ISender sender) : Endpoint<CheckoutV2Command, int>
{
    public override void Configure()
    {
        Post("/api/{version}/orders/checkout");
        Version(2);
        AllowAnonymous();
        Tags("Orders");
        Summary(s =>
        {
            s.Summary = "Create an order";
            s.Description = "Creates a new order from the checkout details and returns its identifier.";
            s.Response<int>(StatusCodes.Status200OK, "The identifier of the newly created order.");
            s.Response<ProblemDetails>(StatusCodes.Status400BadRequest, "The checkout request is invalid.");
        });
    }

    public override async Task HandleAsync(CheckoutV2Command req, CancellationToken ct)
    {
        var result = await sender.Send(req, ct);
        if (result.IsFailure)
        {
            await ProblemDetailsWriter.WriteAsync(HttpContext, result.Error, ct);
            return;
        }

        await Send.OkAsync(result.Value, ct);
    }
}