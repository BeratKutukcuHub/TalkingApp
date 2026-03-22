using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Identity.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Domain.Entities;
using TalkingAppMvp.APP.ContextService.Persistence;
using Microsoft.EntityFrameworkCore;

namespace TalkingAppMvp.APP.Identity.Infrastructure.Repositories;

public class UserRepository : GenericRepository<User, BaseDatabaseContext>, IUserRepository
{
    public UserRepository(BaseDatabaseContext context) : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken, bool tracking = false)
    => await FindOneAsync(u => u.Email == email, cancellationToken, tracking);

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken, bool tracking = false)
    => await FindOneAsync(u => u.Username == username, cancellationToken, tracking);

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken)
    {
        var user = await FindOneAsync(u => u.Email == email, cancellationToken, tracking: false);
        return user != null;
    }

    public async Task<bool> ExistsByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        var user = await FindOneAsync(u => u.Username == username, cancellationToken, tracking: false);
        return user != null;
    }

    public async Task<User?> GetByRefreshTokenAsync(string token, CancellationToken cancellationToken, bool tracking = false)
    => await FindOneAsync(u => u.RefreshToken != null && u.RefreshToken.Token == token, cancellationToken, tracking);

    public async Task<bool> ExistsByRefreshTokenAsync(string token, CancellationToken cancellationToken)
    {
        var user = await FindOneAsync(u => u.RefreshToken != null && u.RefreshToken.Token == token, cancellationToken, tracking: false);
        return user != null;
    }

    public async Task<User?> GetByIdWithRolesAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false)
    {
        var query = Database.Set<User>()
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .Where(u => u.Id == userId);

        if (!tracking)
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<User?> GetByIdWithProfileAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false)
    {
        var query = Database.Set<User>()
            .Include(u => u.Profile)
            .Where(u => u.Id == userId);

        if (!tracking)
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<User>> SearchUsersAsync(string query, CancellationToken cancellationToken)
    {
        return await Database.Set<User>()
            .Where(u => !u.IsDeleted && (u.Username.Contains(query) || u.Email.Contains(query)))
            .Take(10)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetTotalUserCountAsync(CancellationToken cancellationToken)
    {
        return await Database.Set<User>()
            .Where(u => !u.IsDeleted)
            .CountAsync(cancellationToken);
    }

    public async Task<int> GetActiveUserCountAsync(CancellationToken cancellationToken)
    {
        return await Database.Set<User>()
            .Where(u => !u.IsDeleted && u.IsActive)
            .CountAsync(cancellationToken);
    }

    public async Task<int> GetBannedUserCountAsync(CancellationToken cancellationToken)
    {
        return await Database.Set<User>()
            .Where(u => !u.IsDeleted && u.IsBanned)
            .CountAsync(cancellationToken);
    }

    public async Task<int> GetNewUsersTodayCountAsync(CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        return await Database.Set<User>()
            .Where(u => !u.IsDeleted && u.CreatedAt >= today)
            .CountAsync(cancellationToken);
    }

    public async Task<Dictionary<string, int>> GetUsersByRoleAsync(CancellationToken cancellationToken)
    {
        var result = await Database.Set<UserRole>()
            .Include(ur => ur.Role)
            .Include(ur => ur.User)
            .Where(ur => !ur.IsDeleted && !ur.User.IsDeleted && !ur.Role.IsDeleted)
            .GroupBy(ur => ur.Role.Name)
            .Select(g => new { RoleName = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return result.ToDictionary(x => x.RoleName, x => x.Count);
    }

    public async Task<Dictionary<string, int>> GetUserRegistrationsByMonthAsync(CancellationToken cancellationToken)
    {
        var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
        
        var result = await Database.Set<User>()
            .Where(u => !u.IsDeleted && u.CreatedAt >= sixMonthsAgo)
            .GroupBy(u => new { u.CreatedAt.Year, u.CreatedAt.Month })
            .Select(g => new { 
                Month = $"{g.Key.Year}-{g.Key.Month:D2}", 
                Count = g.Count() 
            })
            .ToListAsync(cancellationToken);

        return result.ToDictionary(x => x.Month, x => x.Count);
    }
}
