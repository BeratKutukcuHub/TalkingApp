using TalkingAppMvp.APP.Subscriber.Domain.Entities;
using TalkingAppMvp.APP.Subscriber.Domain.ValueObjects;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Subscriber.Application.Interfaces;

public interface IPlanService : IGenericService<Plan>
{
    Task<Plan> CreatePlanAsync(
        string name,
        string description,
        decimal price,
        int durationInDays,
        PlanLimits limits,
        CancellationToken cancellationToken);

    Task<Plan> UpdatePlanAsync(
        Guid planId,
        string name,
        string description,
        decimal price,
        int durationInDays,
        PlanLimits limits,
        CancellationToken cancellationToken);

    Task<Plan> ActivatePlanAsync(Guid planId, CancellationToken cancellationToken);
    Task<Plan> DeactivatePlanAsync(Guid planId, CancellationToken cancellationToken);
    Task<List<Plan>> GetAllActivePlansAsync(CancellationToken cancellationToken);
    Task<List<Plan>> GetActivePlansAsync(CancellationToken cancellationToken);
}




