using FluentValidation;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Queries_Commands;

namespace TalkingAppMvp.APP.Payment.Application.Features.Payment.Validators;

public class GetPaymentByConversationIdQueryValidator : AbstractValidator<GetPaymentByConversationIdQuery>
{
    public GetPaymentByConversationIdQueryValidator()
    {
        RuleFor(x => x.ConversationId)
            .NotEmpty().WithMessage("ConversationId is required")
            .MaximumLength(100).WithMessage("ConversationId cannot exceed 100 characters");
    }
}











