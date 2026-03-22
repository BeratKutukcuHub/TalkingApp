using FluentValidation;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Validators;

public class GetUserRoomsQueryValidator : AbstractValidator<GetUserRoomsQuery>
{
    public GetUserRoomsQueryValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty()
            .WithMessage("User ID is required");
    }
}