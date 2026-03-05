using FluentValidation;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Validators;

public class AssignRoleToUserCommandValidator : AbstractValidator<AssignRoleToUserCommand>
{
    public AssignRoleToUserCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("Role ID is required");
    }
}

