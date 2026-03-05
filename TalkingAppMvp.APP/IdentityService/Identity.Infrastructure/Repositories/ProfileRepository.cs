using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Identity.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Domain.Entities;
using TalkingAppMvp.APP.Identity.Infrastructure.Persistence;

namespace TalkingAppMvp.APP.Identity.Infrastructure.Repositories;

public class ProfileRepository : GenericRepository<Profile, IdentityDbContext>, IProfileRepository
{
    public ProfileRepository(IdentityDbContext context) : base(context) { }

    public async Task<Profile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false)
    {
        return await FindOneAsync(p => p.UserId == userId, cancellationToken, tracking);
    }

    public async Task<bool> ExistsByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await GetByUserIdAsync(userId, cancellationToken, tracking: false) != null;
    }
}
