using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Identity.Application.Services;

public interface IRoleService : IGenericService<Domain.Entities.Role>
{
    Task<List<Domain.Entities.Role>> GetActiveRolesAsync(CancellationToken cancellationToken);
    Task<Guid> CreateRoleAsync(string name, string description, CancellationToken cancellationToken);
    Task<Guid> UpdateRoleAsync(Guid roleId, string name, string description, CancellationToken cancellationToken);
    Task<bool> ActivateRoleAsync(Guid roleId, CancellationToken cancellationToken);
    Task<bool> DeactivateRoleAsync(Guid roleId, CancellationToken cancellationToken);
    Task<bool> AssignRoleToUserAsync(Guid userId, Guid roleId, CancellationToken cancellationToken);
    Task<bool> RemoveRoleFromUserAsync(Guid userId, Guid roleId, CancellationToken cancellationToken);
}
