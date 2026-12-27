using FluentValidation;

namespace Ordering.Application.Features.GetPagedOrders;

public sealed class GetPagedOrdersQueryValidator : AbstractValidator<GetPagedOrdersQuery>
{
    public GetPagedOrdersQueryValidator()
    {
        RuleFor(query => query.PageNumber)
            .GreaterThan(0);

        RuleFor(query => query.PageSize)
            .GreaterThan(0);
    }
}
