using MessageInterfaces = TalkingAppMvp.APP.Message.Application.Interfaces;
using IdentityInterfaces = TalkingAppMvp.APP.Identity.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Providers;

namespace TalkingAppMvp.APP.TalkingApp.API.Concretes;

public class MessageServiceUserAdapter : MessageInterfaces.IUserQueryService
{
    private readonly IdentityInterfaces.IUserQueryService _identityUserService;

    public MessageServiceUserAdapter(IdentityInterfaces.IUserQueryService identityUserService)
    {
        _identityUserService = identityUserService;
    }

    public async Task<List<MessageInterfaces.UserSearchResultDto>> SearchUsersAsync(string query, CancellationToken cancellationToken)
    {
        var identityUsers = await _identityUserService.SearchUsersAsync(
            new IdentityInterfaces.UserSearchFilter { SearchTerm = query }, 
            Pagination.PaginationRequest(1, 50), 
            cancellationToken);

        return identityUsers.Datas.Select(user => new MessageInterfaces.UserSearchResultDto(
            user.Id,
            user.Username,
            user.Email
        )).ToList();
    }

    public async Task<MessageInterfaces.UserSearchResultDto?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        var identityUsers = await _identityUserService.SearchUsersAsync(
            new IdentityInterfaces.UserSearchFilter { Username = username }, 
            Pagination.PaginationRequest(1, 1), 
            cancellationToken);

        var user = identityUsers.Datas.FirstOrDefault();
        return user == null ? null : new MessageInterfaces.UserSearchResultDto(
            user.Id,
            user.Username,
            user.Email
        );
    }

    public async Task<MessageInterfaces.UserSearchResultDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        var identityUsers = await _identityUserService.SearchUsersAsync(
            new IdentityInterfaces.UserSearchFilter { SearchTerm = userId.ToString() }, 
            Pagination.PaginationRequest(1, 1), 
            cancellationToken);

        var user = identityUsers.Datas.FirstOrDefault(u => u.Id == userId);
        return user == null ? null : new MessageInterfaces.UserSearchResultDto(
            user.Id,
            user.Username,
            user.Email
        );
    }
}