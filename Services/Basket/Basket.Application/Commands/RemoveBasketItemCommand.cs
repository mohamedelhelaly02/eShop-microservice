using Basket.Application.Responses;
using MediatR;

namespace Basket.Application.Commands;

public sealed record RemoveBasketItemCommand(
    string UserName,
    string ProductId) : IRequest<BasketDto?>;
