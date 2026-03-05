using FluentValidation;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Validators;

public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(x => x.EmailOrUsername)
            .NotEmpty().WithMessage("Email or username is required")
            .MaximumLength(100).WithMessage("Email or username must not exceed 100 characters");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required");
    }
}

