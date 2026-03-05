using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Identity.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Domain.Entities;
using TalkingAppMvp.APP.Identity.Infrastructure.Persistence;

namespace TalkingAppMvp.APP.Identity.Infrastructure.Repositories;

public class RoleRepository : GenericRepository<Role, IdentityDbContext>, IRoleRepository
{
    public RoleRepository(IdentityDbContext context) : base(context) { }

    public async Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken, bool tracking = false)
    {
        return await FindOneAsync(r => r.Name == name, cancellationToken, tracking);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await GetByNameAsync(name, cancellationToken, tracking: false) != null;
    }

    public async Task<List<Role>> GetActiveRolesAsync(CancellationToken cancellationToken)
    {
        return await FindAllAsync(r => r.IsActive, cancellationToken, tracking: false);
    }
}
