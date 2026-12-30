using Asp.Versioning;
using AutoMapper;
using Basket.Application.Commands;
using Basket.Application.Queries;
using Basket.Core.Entities;
using EventBus.Messages;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Basket.Api.Controllers;

[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/basket")]
[ApiController]
public class BasketV2Controller(
    ISender sender,
    IMapper mapper,
    IPublishEndpoint publishEndpoint,
    ILogger<BasketV2Controller> logger) : ControllerBase
{
    [HttpPost]
    [Route("[action]")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Checkout(
      [FromBody] BasketCheckoutV2 request,
      CancellationToken cancellationToken)
    {
        var basket = await sender.Send(new GetBasketQuery(request.UserName), cancellationToken);
        if (basket is null)
            return BadRequest();

        var eventMsg = mapper.Map<CheckoutBasketV2Event>(request);

        eventMsg.TotalPrice = basket.TotalPrice;

        await publishEndpoint.Publish(eventMsg, cancellationToken);

        logger.LogInformation("Basket published for {0} with v2 endpoint", basket.UserName);

        await sender.Send(new DeleteBasketCommand(request.UserName), cancellationToken);

        return Accepted();
    }
}
