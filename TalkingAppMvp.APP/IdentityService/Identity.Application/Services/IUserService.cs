using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.DTOs;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;

namespace TalkingAppMvp.APP.Identity.Application.Services;

public interface IUserService : IGenericService<Domain.Entities.User>
{
    Task<Domain.Entities.User?> GetByIdWithRolesAsync(Guid id, CancellationToken cancellationToken);
    Task<Domain.Entities.User?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
    Task<List<Domain.Entities.User>> SearchUsersAsync(string query, CancellationToken cancellationToken);
    Task<Guid> RegisterUserAsync(string username, string email, string password, string firstName, string lastName, Guid planId, CancellationToken cancellationToken);
    Task<(Guid UserId, string AccessToken, string RefreshToken)> LoginUserAsync(string emailOrUsername, string password, CancellationToken cancellationToken);
    Task<(string AccessToken, string RefreshToken)> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken);
    
    // Admin methods
    Task BanUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task UnbanUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<MessageDto>> GetUserMessagesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<UserActivityResult> GetUserActivityAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<UserStatisticsResult> GetUserStatisticsAsync(CancellationToken cancellationToken = default);
}

public record UserActivityResult(
    Guid UserId,
    string Username,
    DateTime LastLoginAt,
    int TotalMessages,
    int TotalRooms,
    bool IsActive,
    bool IsBanned,
    List<RecentActivityResult> RecentActivities
);

public record RecentActivityResult(
    string ActivityType,
    string Description,
    DateTime Timestamp
);

public record UserStatisticsResult(
    int TotalUsers,
    int ActiveUsers,
    int BannedUsers,
    int NewUsersToday,
    Dictionary<string, int> UsersByRole,
    Dictionary<string, int> UserRegistrationsByMonth
);
