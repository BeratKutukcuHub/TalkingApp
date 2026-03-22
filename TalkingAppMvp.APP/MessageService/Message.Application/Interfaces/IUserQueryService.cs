namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IUserQueryService
{
    Task<List<UserSearchResultDto>> SearchUsersAsync(string query, CancellationToken cancellationToken);
    Task<UserSearchResultDto?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
    Task<UserSearchResultDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken);
}

public record UserSearchResultDto(
    Guid Id,
    string Username,
    string Email
);