using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Responses;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Handlers;

public class GetUserRolesQueryHandler : BaseHandler<GetUserRolesQuery, List<GetRoleResponse>, GetUserRolesQueryHandler>
{
    private readonly IUserService _userService;

    public GetUserRolesQueryHandler(
        IServiceContext context,
        IUserService userService)
        : base(context)
    {
        _userService = userService;
    }

    public override async Task<List<GetRoleResponse>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken)
    {
        var user = await _userService.GetByIdWithRolesAsync(request.UserId, cancellationToken);

        if (user == null)
        {
            return new List<GetRoleResponse>();
        }

        return user.UserRoles
            .Select(ur => new GetRoleResponse(
                ur.Role.Id,
                ur.Role.Name,
                ur.Role.Description,
                ur.Role.IsActive,
                ur.Role.CreatedAt))
            .ToList();
    }
}








