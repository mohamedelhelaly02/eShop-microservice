using Basket.Application.Responses;
using MediatR;

namespace Basket.Application.Commands;

public sealed record UpdateBasketItemQuantityCommand(
    string UserName,
    string ProductId,
    int Quantity) : IRequest<BasketDto?>;
