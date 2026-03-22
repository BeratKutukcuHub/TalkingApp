using FluentValidation;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Queries_Commands;

namespace TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Validators;

public class UpdateInviteSettingsCommandValidator : AbstractValidator<UpdateInviteSettingsCommand>
{
    public UpdateInviteSettingsCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
