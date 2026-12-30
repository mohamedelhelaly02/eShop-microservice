using FluentValidation;

namespace Ordering.Application.Features.CheckoutV2;

public class CheckoutV2Validator : AbstractValidator<CheckoutV2Command>
{
    public CheckoutV2Validator()
    {
        RuleFor(o => o.UserName)
            .NotEmpty()
            .WithMessage("{UserName} is required.")
            .NotNull()
            .MaximumLength(70)
            .WithMessage("{UserName} must not exceed 70 characters.");

        RuleFor(o => o.TotalPrice)
            .NotNull()
            .NotEmpty()
            .WithMessage("{TotalPrice} is required.")
            .GreaterThan(-1)
            .WithMessage("{TotalPrice} should not be -ve");
    }
}
