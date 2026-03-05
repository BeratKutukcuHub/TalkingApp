using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Identity.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Domain.Entities;
using TalkingAppMvp.APP.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace TalkingAppMvp.APP.Identity.Infrastructure.Repositories;

public class UserRepository : GenericRepository<User, IdentityDbContext>, IUserRepository
{
    public UserRepository(IdentityDbContext context) : base(context)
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
}
