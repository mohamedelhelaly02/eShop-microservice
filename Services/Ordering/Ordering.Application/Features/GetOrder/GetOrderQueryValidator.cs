using FluentValidation;

namespace Ordering.Application.Features.GetOrder;

public sealed class GetOrderQueryValidator : AbstractValidator<GetOrderQuery>
{
    public GetOrderQueryValidator()
    {
        RuleFor(query => query.Id)
            .GreaterThan(0);
    }
}
