using FluentValidation;
using TalkingAppMvp.APP.Payment.Application.Features.Payment.Queries_Commands;

namespace TalkingAppMvp.APP.Payment.Application.Features.Payment.Validators;

public class ProcessWebhookCommandValidator : AbstractValidator<ProcessWebhookCommand>
{
    public ProcessWebhookCommandValidator()
    {
        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Token is required");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required");

        RuleFor(x => x.ConversationId)
            .NotEmpty().WithMessage("ConversationId is required");

        RuleFor(x => x.PaymentId)
            .NotEmpty().WithMessage("PaymentId is required");

        RuleFor(x => x.PaidPrice)
            .GreaterThan(0).WithMessage("PaidPrice must be greater than 0");
    }
}











