using FluentValidation;
using TalkingAppMvp.APP.Identity.Application.Features.Profile.Queries_Commands;

namespace TalkingAppMvp.APP.Identity.Application.Features.Profile.Validators;

public class CreateProfileCommandValidator : AbstractValidator<CreateProfileCommand>
{
    public CreateProfileCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");
    }
}

