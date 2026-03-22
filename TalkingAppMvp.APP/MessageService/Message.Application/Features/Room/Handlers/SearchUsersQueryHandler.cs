using MediatR;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Handlers;

public class SearchUsersQueryHandler : BaseHandler<SearchUsersQuery, List<SearchUserResponse>, SearchUsersQueryHandler>
{
    private readonly IUserQueryService _userQueryService;

    public SearchUsersQueryHandler(
        IServiceContext context,
        IUserQueryService userQueryService)
        : base(context)
    {
        _userQueryService = userQueryService;
    }

    public override async Task<List<SearchUserResponse>> Handle(SearchUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userQueryService.SearchUsersAsync(request.Query, cancellationToken);

        return users.Select(u => new SearchUserResponse(u.Id, u.Username, u.Email)).ToList();
    }
}
