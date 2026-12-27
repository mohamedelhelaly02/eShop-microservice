using FluentValidation;

namespace Ordering.Application.Features.DeleteOrder;

public sealed class DeleteOrderCommandValidator : AbstractValidator<DeleteOrderCommand>
{
    public DeleteOrderCommandValidator()
    {
        RuleFor(command => command.OrderId)
            .GreaterThan(0);
    }
}
