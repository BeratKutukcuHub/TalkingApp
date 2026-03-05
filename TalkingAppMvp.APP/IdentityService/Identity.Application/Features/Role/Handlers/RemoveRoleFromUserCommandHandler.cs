using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Handlers;

public class RemoveRoleFromUserCommandHandler : BaseHandler<RemoveRoleFromUserCommand, bool, RemoveRoleFromUserCommandHandler>
{
    private readonly IRoleService _roleService;

    public RemoveRoleFromUserCommandHandler(
        IHandlerContext context,
        IRoleService roleService)
        : base(context)
    {
        _roleService = roleService;
    }

    public override async Task<bool> Handle(RemoveRoleFromUserCommand request, CancellationToken cancellationToken)
    {
        return await _roleService.RemoveRoleFromUserAsync(request.UserId, request.RoleId, cancellationToken);
    }
}








