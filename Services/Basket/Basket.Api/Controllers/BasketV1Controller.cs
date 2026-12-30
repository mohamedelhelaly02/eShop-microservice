using Asp.Versioning;
using AutoMapper;
using Basket.Application.Commands;
using Basket.Application.Queries;
using Basket.Application.Responses;
using Basket.Core.Entities;
using EventBus.Messages;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Basket.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/basket")]
public class BasketV1Controller(
    ISender sender,
    IMapper mapper,
    IPublishEndpoint publishEndpoint,
    ILogger<BasketV1Controller> logger) : ControllerBase
{
    [HttpGet]
    [Route("[action]/{userName}")]
    [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBasket(string userName)
    {
        var basket = await sender.Send(new GetBasketQuery(userName));
        return basket is null ? NotFound() : Ok(basket);
    }

    [HttpPost]
    [Route("[action]")]
    [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddBasketItem(
        AddBasketItemCommand command,
        CancellationToken cancellationToken)
        => Ok(await sender.Send(command, cancellationToken));

    [HttpPut]
    [Route("[action]")]
    [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateBasket(
        UpdateBasketCommand command,
        CancellationToken cancellationToken)
        => Ok(await sender.Send(command, cancellationToken));

    [HttpDelete]
    [Route("[action]/{userName}")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    public async Task<IActionResult> DeleteBasket(
        string userName,
        CancellationToken cancellationToken)
        => Ok(await sender.Send(new DeleteBasketCommand(userName), cancellationToken));

    [HttpDelete]
    [Route("[action]/{userName}/{productId}")]
    [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveBasketItem(
        string userName,
        string productId,
        CancellationToken cancellationToken)
    {
        var basket = await sender.Send(
            new RemoveBasketItemCommand(userName, productId),
            cancellationToken);

        return basket is null ? NotFound() : Ok(basket);
    }

    [HttpPatch]
    [Route("[action]/{userName}/{productId}/{quantity:int}")]
    [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateBasketItemQuantity(
        string userName,
        string productId,
        int quantity,
        CancellationToken cancellationToken)
    {
        var basket = await sender.Send(
            new UpdateBasketItemQuantityCommand(userName, productId, quantity),
            cancellationToken);

        return basket is null ? NotFound() : Ok(basket);
    }

    [HttpPost]
    [Route("[action]")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Checkout(
        [FromBody] BasketCheckout request,
        CancellationToken cancellationToken)
    {
        var basket = await sender.Send(new GetBasketQuery(request.UserName), cancellationToken);
        if (basket is null)
            return BadRequest();

        var eventMsg = mapper.Map<CheckoutBasketEvent>(request);

        eventMsg.TotalPrice = basket.TotalPrice;

        await publishEndpoint.Publish(eventMsg, cancellationToken);

        await sender.Send(new DeleteBasketCommand(request.UserName), cancellationToken);

        if (logger.IsEnabled(LogLevel.Information))
            logger.LogInformation("basket checkout completed successfully.");

        return Accepted();
    }
}
