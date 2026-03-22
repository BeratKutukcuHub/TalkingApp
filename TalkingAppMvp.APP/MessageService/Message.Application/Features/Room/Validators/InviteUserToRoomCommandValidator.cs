using FluentValidation;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Validators;

public class InviteUserToRoomCommandValidator : AbstractValidator<InviteUserToRoomCommand>
{
    public InviteUserToRoomCommandValidator()
    {
        RuleFor(x => x.RoomId)
            .NotEmpty();

        RuleFor(x => x.Username)
            .NotEmpty()
            .MaximumLength(100);
    }
}
