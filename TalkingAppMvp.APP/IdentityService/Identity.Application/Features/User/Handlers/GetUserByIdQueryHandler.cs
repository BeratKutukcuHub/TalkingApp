using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.User.Responses;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Handlers;

public class GetUserByIdQueryHandler : BaseHandler<GetUserByIdQuery, GetUserResponse?, GetUserByIdQueryHandler>
{
    private readonly IUserService _userService;

    public GetUserByIdQueryHandler(
        IServiceContext context,
        IUserService userService)
        : base(context)
    {
        _userService = userService;
    }

    public override async Task<GetUserResponse?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _userService.GetByIdAsync(request.Id, cancellationToken);

        if (user == null)
        {
            return null;
        }

        return new GetUserResponse(
            user.Id,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            user.CreatedAt
        );
    }
}







