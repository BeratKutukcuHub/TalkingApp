using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.User.Responses;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Handlers;

public class RefreshTokenCommandHandler : BaseHandler<RefreshTokenCommand, RefreshTokenResponse, RefreshTokenCommandHandler>
{
    private readonly IUserService _userService;

    public RefreshTokenCommandHandler(
        IServiceContext context,
        IUserService userService)
        : base(context)
    {
        _userService = userService;
    }

    public override async Task<RefreshTokenResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var (accessToken, refreshToken) = await _userService.RefreshTokenAsync(request.RefreshToken, cancellationToken);

        return new RefreshTokenResponse(accessToken, refreshToken);
    }
}







