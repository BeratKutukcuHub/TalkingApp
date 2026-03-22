using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Domain.Entities;

namespace TalkingAppMvp.APP.Identity.Application.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken, bool tracking = false);
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken, bool tracking = false);
    Task<List<User>> SearchUsersAsync(string query, CancellationToken cancellationToken);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken);
    Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken);
    Task<User?> GetByRefreshTokenAsync(string token, CancellationToken cancellationToken, bool tracking = false);
    Task<bool> ExistsByRefreshTokenAsync(string token, CancellationToken cancellationToken);
    Task<User?> GetByIdWithRolesAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false);
    Task<User?> GetByIdWithProfileAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false);
    
    // Admin methods
    Task<int> GetTotalUserCountAsync(CancellationToken cancellationToken);
    Task<int> GetActiveUserCountAsync(CancellationToken cancellationToken);
    Task<int> GetBannedUserCountAsync(CancellationToken cancellationToken);
    Task<int> GetNewUsersTodayCountAsync(CancellationToken cancellationToken);
    Task<Dictionary<string, int>> GetUsersByRoleAsync(CancellationToken cancellationToken);
    Task<Dictionary<string, int>> GetUserRegistrationsByMonthAsync(CancellationToken cancellationToken);
}
