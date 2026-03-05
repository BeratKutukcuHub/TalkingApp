using FluentValidation;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Queries_Commands;

namespace TalkingAppMvp.APP.Payment.Application.Features.Payment.Validators;

public class GetPaymentByOrderIdQueryValidator : AbstractValidator<GetPaymentByOrderIdQuery>
{
    public GetPaymentByOrderIdQueryValidator()
    {
        RuleFor(x => x.OrderId)
            .NotEmpty().WithMessage("OrderId is required");
    }
}











