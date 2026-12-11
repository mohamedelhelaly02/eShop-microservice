using Basket.Application.Responses;
using MediatR;

namespace Basket.Application.Commands;

public sealed record UpdateBasketCommand(
    BasketDto Basket) : IRequest<BasketDto>;
