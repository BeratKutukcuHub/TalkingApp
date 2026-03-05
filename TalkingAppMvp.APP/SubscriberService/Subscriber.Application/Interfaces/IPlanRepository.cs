using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Domain.Entities;

namespace TalkingAppMvp.APP.Subscriber.Application.Interfaces;

public interface IPlanRepository : IGenericRepository<Plan>
{
    Task<Plan?> GetByNameAsync(string name, CancellationToken cancellationToken, bool tracking = false);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken);
    Task<List<Plan>> GetAllActiveAsync(CancellationToken cancellationToken);
}




