using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Handlers;

public class AssignRoleToUserCommandHandler : BaseHandler<AssignRoleToUserCommand, bool, AssignRoleToUserCommandHandler>
{
    private readonly IRoleService _roleService;

    public AssignRoleToUserCommandHandler(
        IServiceContext context,
        IRoleService roleService)
        : base(context)
    {
        _roleService = roleService;
    }

    public override async Task<bool> Handle(AssignRoleToUserCommand request, CancellationToken cancellationToken)
    {
        return await _roleService.AssignRoleToUserAsync(request.UserId, request.RoleId, cancellationToken);
    }
}








