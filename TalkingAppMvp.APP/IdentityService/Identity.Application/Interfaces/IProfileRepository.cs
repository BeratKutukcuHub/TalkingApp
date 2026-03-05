using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Domain.Entities;

namespace TalkingAppMvp.APP.Identity.Application.Interfaces;

public interface IProfileRepository : IGenericRepository<Profile>
{
    Task<Profile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false);
    Task<bool> ExistsByUserIdAsync(Guid userId, CancellationToken cancellationToken);
}
