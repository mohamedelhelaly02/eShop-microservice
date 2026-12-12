using MediatR;

namespace Discount.Application.Commands;

public sealed record DeleteDiscountCommand(string ProductId) : IRequest<bool>;
