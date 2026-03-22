using FluentValidation;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Validators;

public class GetRoomUsersQueryValidator : AbstractValidator<GetRoomUsersQuery>
{
    public GetRoomUsersQueryValidator()
    {
        RuleFor(x => x.RoomId)
            .NotEmpty()
            .WithMessage("Room ID is required");
    }
}