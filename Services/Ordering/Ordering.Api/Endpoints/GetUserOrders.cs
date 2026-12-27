using Carter;
using MediatR;
using Ordering.Application.Features.GetUserOrders;

namespace Ordering.Api.Endpoints;

public sealed class GetUserOrders : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/orders/{userName}", async (
            string userName,
            ISender sender,
            CancellationToken cancellationToken = default) =>
        {
            return Results.Ok(await sender.Send(new GetUserOrdersQuery(userName), cancellationToken));
        }).WithName("GetUserOrders")
          .WithTags("Orders");
    }
}