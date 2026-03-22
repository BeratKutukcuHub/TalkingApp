using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Features.User.Responses;
using TalkingAppMvp.APP.Identity.Application.Interfaces;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Handlers;

public class GetUserByUsernameQueryHandler : BaseHandler<GetUserByUsernameQuery, GetUserResponse?, GetUserByUsernameQueryHandler>
{
    private readonly IUserRepository _userRepository;

    public GetUserByUsernameQueryHandler(
        IServiceContext context,
        IUserRepository userRepository)
        : base(context)
    {
        _userRepository = userRepository;
    }

    public override async Task<GetUserResponse?> Handle(GetUserByUsernameQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);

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
