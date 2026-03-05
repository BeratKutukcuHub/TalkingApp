using FluentValidation;
using TalkingAppMvp.APP.Order.Application.Features.Order.Queries_Commands;

namespace TalkingAppMvp.APP.Order.Application.Features.Order.Validators;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.PlanId)
            .NotEmpty()
            .WithMessage("PlanId is required");

        RuleFor(x => x.PlanName)
            .NotEmpty()
            .WithMessage("PlanName is required")
            .MaximumLength(200)
            .WithMessage("PlanName must not exceed 200 characters");

        RuleFor(x => x.PlanPrice)
            .GreaterThan(0)
            .WithMessage("PlanPrice must be greater than 0");

        RuleFor(x => x.PlanDescription)
            .NotEmpty()
            .WithMessage("PlanDescription is required");
    }
}



