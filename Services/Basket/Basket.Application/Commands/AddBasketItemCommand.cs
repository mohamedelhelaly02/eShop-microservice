using Basket.Application.Responses;
using MediatR;

namespace Basket.Application.Commands;

public sealed record AddBasketItemCommand(
    string UserName,
    BasketItemCreateDto BasketItem) : IRequest<BasketDto>;