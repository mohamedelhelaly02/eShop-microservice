using FluentValidation;

namespace Ordering.Application.Features.Checkout;

public sealed class CheckoutCommandValidator : AbstractValidator<CheckoutCommand>
{
    public CheckoutCommandValidator()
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

        RuleFor(o => o.Email)
            .NotNull()
            .NotEmpty()
            .WithMessage("{Email} is required.")
            .EmailAddress()
            .WithMessage("Not in a valid email format.");

        RuleFor(o => o.FirstName)
            .NotNull()
            .NotEmpty()
            .WithMessage("{FirstName} is required.");


        RuleFor(o => o.LastName)
            .NotEmpty()
            .NotNull()
            .WithMessage("{LastName} is required.");
    }
}
