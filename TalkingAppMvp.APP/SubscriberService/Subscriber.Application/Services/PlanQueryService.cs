using AutoMapper;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Providers;
using Microsoft.EntityFrameworkCore;

namespace TalkingAppMvp.APP.Subscriber.Application.Services;

public class PlanQueryService : IPlanQueryService
{
    private readonly IPlanRepository _planRepository;
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IMapper _mapper;
    private readonly ILogSerilog<PlanQueryService> _logger;

    public PlanQueryService(
        IPlanRepository planRepository,
        ISubscriptionRepository subscriptionRepository,
        IMapper mapper,
        ILogSerilog<PlanQueryService> logger)
    {
        _planRepository = planRepository;
        _subscriptionRepository = subscriptionRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PlanDto?> GetPlanByIdAsync(Guid planId, CancellationToken cancellationToken)
    {
        var logSource = new LogSource(nameof(PlanQueryService), nameof(GetPlanByIdAsync));
        _logger.Information($"Getting plan by id: {planId}", logSource);

        var plan = await _planRepository.GetByIdAsync(planId, cancellationToken);

        if (plan == null)
        {
            _logger.Warning($"Plan not found: {planId}", logSource);
            return null;
        }

        return _mapper.Map<PlanDto>(plan);
    }

    public async Task<List<PlanDto>> GetAvailablePlansForUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var logSource = new LogSource(nameof(PlanQueryService), nameof(GetAvailablePlansForUserAsync));
        _logger.Information($"Getting available plans for user: {userId}", logSource);

        var userSubscription = await _subscriptionRepository.GetByUserIdWithPlanAsync(userId, cancellationToken);
        var currentPlanId = userSubscription?.PlanId;

        var allActivePlans = await _planRepository.GetAllActiveAsync(cancellationToken);

        var availablePlans = allActivePlans
            .Where(p => p.Id != currentPlanId)
            .ToList();

        return _mapper.Map<List<PlanDto>>(availablePlans);
    }
}
