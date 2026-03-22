using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Responses;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Handlers;

public class GetAllActiveRolesQueryHandler : BaseHandler<GetAllActiveRolesQuery, List<GetRoleResponse>, GetAllActiveRolesQueryHandler>
{
    private readonly IRoleService _roleService;

    public GetAllActiveRolesQueryHandler(
        IServiceContext context,
        IRoleService roleService)
        : base(context)
    {
        _roleService = roleService;
    }

    public override async Task<List<GetRoleResponse>> Handle(GetAllActiveRolesQuery request, CancellationToken cancellationToken)
    {
        var roles = await _roleService.GetActiveRolesAsync(cancellationToken);

        return roles.Select(r => new GetRoleResponse(r.Id, r.Name, r.Description, r.IsActive, r.CreatedAt)).ToList();
    }
}








