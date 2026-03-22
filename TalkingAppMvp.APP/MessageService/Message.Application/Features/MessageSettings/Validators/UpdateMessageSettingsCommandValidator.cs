using FluentValidation;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Queries_Commands;

namespace TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Validators;

public class UpdateMessageSettingsCommandValidator : AbstractValidator<UpdateMessageSettingsCommand>
{
    public UpdateMessageSettingsCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.BubbleColor)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.FontColor)
            .NotEmpty()
            .MaximumLength(20);
    }
}
