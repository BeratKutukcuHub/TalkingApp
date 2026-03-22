using FluentValidation;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Validators;

public class SearchUsersQueryValidator : AbstractValidator<SearchUsersQuery>
{
    public SearchUsersQueryValidator()
    {
        RuleFor(x => x.Query)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100);
    }
}
