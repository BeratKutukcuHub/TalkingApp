using FluentValidation;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Validators;

public class CreateRoomCommandValidator : AbstractValidator<CreateRoomCommand>
{
    public CreateRoomCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Avatar)
            .MaximumLength(10)
            .When(x => !string.IsNullOrEmpty(x.Avatar));
    }
}
