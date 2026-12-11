using Asp.Versioning;
using Basket.Application.Commands;
using Basket.Application.Queries;
using Basket.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Basket.Api.Controllers;

[ApiController]
[ApiVersion(1)]
[Route("api/v{version:apiVersion}/basket")]
public class BasketController(ISender sender) : ControllerBase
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
}
