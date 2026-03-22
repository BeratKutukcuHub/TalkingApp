using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Handlers;

public class ActivateRoleCommandHandler : BaseHandler<ActivateRoleCommand, bool, ActivateRoleCommandHandler>
{
    private readonly IRoleService _roleService;

    public ActivateRoleCommandHandler(
        IServiceContext context,
        IRoleService roleService)
        : base(context)
    {
        _roleService = roleService;
    }

    public override async Task<bool> Handle(ActivateRoleCommand request, CancellationToken cancellationToken)
    {
        return await _roleService.ActivateRoleAsync(request.RoleId, cancellationToken);
    }
}








