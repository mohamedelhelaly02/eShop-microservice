using MediatR;
using Ordering.Application.Common;

namespace Ordering.Application.Features.DeleteOrder;

public record DeleteOrderCommand(int OrderId) : IRequest<Result>;
