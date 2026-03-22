using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Responses;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Handlers;

public class CreateRoleCommandHandler : BaseHandler<CreateRoleCommand, CreateRoleResponse, CreateRoleCommandHandler>
{
    private readonly IRoleService _roleService;

    public CreateRoleCommandHandler(
        IServiceContext context,
        IRoleService roleService)
        : base(context)
    {
        _roleService = roleService;
    }

    public override async Task<CreateRoleResponse> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        var roleId = await _roleService.CreateRoleAsync(request.Name, request.Description, cancellationToken);

        return new CreateRoleResponse(roleId);
    }
}








