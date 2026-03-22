using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.User.Responses;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Handlers;

public class LoginUserCommandHandler : BaseHandler<LoginUserCommand, LoginUserResponse, LoginUserCommandHandler>
{
    private readonly IUserService _userService;

    public LoginUserCommandHandler(
        IServiceContext context,
        IUserService userService)
        : base(context)
    {
        _userService = userService;
    }

    public override async Task<LoginUserResponse> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var (userId, accessToken, refreshToken) = await _userService.LoginUserAsync(
            request.EmailOrUsername,
            request.Password,
            cancellationToken);

        // Get user details for response
        var user = await _userService.GetByIdWithRolesAsync(userId, cancellationToken);
        var roles = user?.UserRoles.Select(ur => ur.Role.Name).ToList() ?? new List<string>();

        return new LoginUserResponse(
            userId, 
            accessToken, 
            refreshToken,
            user?.Email ?? request.EmailOrUsername,
            user?.Username ?? "",
            roles
        );
    }
}







