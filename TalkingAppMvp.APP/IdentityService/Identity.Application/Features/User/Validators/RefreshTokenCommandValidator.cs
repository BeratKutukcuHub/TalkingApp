using FluentValidation;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Validators;

public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty().WithMessage("Refresh token is required");
    }
}

