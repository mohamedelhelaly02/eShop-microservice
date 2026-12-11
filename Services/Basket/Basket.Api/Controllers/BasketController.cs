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
}
