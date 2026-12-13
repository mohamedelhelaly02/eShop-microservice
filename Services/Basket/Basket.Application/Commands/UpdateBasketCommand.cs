using Basket.Application.Responses;
using MediatR;

namespace Basket.Application.Commands;

public sealed record UpdateBasketCommand(string UserName, List<BasketItemDto> Items) : IRequest<BasketDto>;
