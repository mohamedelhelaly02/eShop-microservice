using FluentValidation;

namespace Ordering.Application.Features.GetUserOrders;

public sealed class GetUserOrdersQueryValidator : AbstractValidator<GetUserOrdersQuery>
{
    public GetUserOrdersQueryValidator()
    {
        RuleFor(query => query.Username)
            .NotEmpty();
    }
}
