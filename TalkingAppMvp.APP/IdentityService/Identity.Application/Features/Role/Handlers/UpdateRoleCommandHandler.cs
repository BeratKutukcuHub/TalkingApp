using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Responses;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Handlers;

public class UpdateRoleCommandHandler : BaseHandler<UpdateRoleCommand, UpdateRoleResponse, UpdateRoleCommandHandler>
{
    private readonly IRoleService _roleService;

    public UpdateRoleCommandHandler(
        IServiceContext context,
        IRoleService roleService)
        : base(context)
    {
        _roleService = roleService;
    }

    public override async Task<UpdateRoleResponse> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var roleId = await _roleService.UpdateRoleAsync(request.RoleId, request.Name, request.Description, cancellationToken);

        return new UpdateRoleResponse(roleId);
    }
}








