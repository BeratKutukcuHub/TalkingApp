namespace TalkingAppMvp.APP.Subscriber.Application.Interfaces;

public interface IPlanQueryService
{
    Task<PlanDto?> GetPlanByIdAsync(Guid planId, CancellationToken cancellationToken);
    Task<List<PlanDto>> GetAvailablePlansForUserAsync(Guid userId, CancellationToken cancellationToken);
}

public record PlanDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int DurationInDays,
    PlanLimitsDto Limits,
    bool IsActive
);
