using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Domain.Entities;

namespace TalkingAppMvp.APP.Identity.Application.Interfaces;

public interface IRoleRepository : IGenericRepository<Role>
{
    Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken, bool tracking = false);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);
    Task<List<Role>> GetActiveRolesAsync(CancellationToken cancellationToken);
}
