using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Handlers;

public class DeactivateRoleCommandHandler : BaseHandler<DeactivateRoleCommand, bool, DeactivateRoleCommandHandler>
{
    private readonly IRoleService _roleService;

    public DeactivateRoleCommandHandler(
        IHandlerContext context,
        IRoleService roleService)
        : base(context)
    {
        _roleService = roleService;
    }

    public override async Task<bool> Handle(DeactivateRoleCommand request, CancellationToken cancellationToken)
    {
        return await _roleService.DeactivateRoleAsync(request.RoleId, cancellationToken);
    }
}








