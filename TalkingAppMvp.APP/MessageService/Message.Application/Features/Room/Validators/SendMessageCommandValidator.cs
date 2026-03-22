using FluentValidation;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Validators;

public class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
    public SendMessageCommandValidator()
    {
        RuleFor(x => x.RoomId)
            .NotEmpty()
            .WithMessage("Room ID is required");

        RuleFor(x => x.Content)
            .NotEmpty()
            .WithMessage("Message content is required")
            .MaximumLength(2000)
            .WithMessage("Message content cannot exceed 2000 characters");
    }
}