using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Responses;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Handlers;

public class GetRoleByIdQueryHandler : BaseHandler<GetRoleByIdQuery, GetRoleResponse?, GetRoleByIdQueryHandler>
{
    private readonly IRoleService _roleService;

    public GetRoleByIdQueryHandler(
        IHandlerContext context,
        IRoleService roleService)
        : base(context)
    {
        _roleService = roleService;
    }

    public override async Task<GetRoleResponse?> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await _roleService.GetByIdAsync(request.RoleId, cancellationToken);

        if (role == null)
        {
            return null;
        }

        return new GetRoleResponse(role.Id, role.Name, role.Description, role.IsActive, role.CreatedAt);
    }
}








