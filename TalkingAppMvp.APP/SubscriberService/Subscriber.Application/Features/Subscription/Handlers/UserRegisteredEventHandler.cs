using MediatR;
using TalkingAppMvp.App.Shared.Application.Events.Mediatr;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;

namespace TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Handlers;

public class UserRegisteredEventHandler : INotificationHandler<UserRegisteredEvent>
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly IPlanService _planService;
    private readonly ILogSerilog<UserRegisteredEventHandler> _logger;

    public UserRegisteredEventHandler(
        ISubscriptionService subscriptionService,
        IPlanService planService,
        ILogSerilog<UserRegisteredEventHandler> logger)
    {
        _subscriptionService = subscriptionService;
        _planService = planService;
        _logger = logger;
    }

    public async Task Handle(UserRegisteredEvent notification, CancellationToken cancellationToken)
    {
        var logSource = new LogSource(nameof(UserRegisteredEventHandler), nameof(Handle));

        try
        {
            var existing = await _subscriptionService.GetUserSubscriptionAsync(notification.UserId, cancellationToken);
            if (existing != null)
            {
                return;
            }

            var plans = await _planService.GetAllActivePlansAsync(cancellationToken);
            if (plans == null || plans.Count == 0)
            {
                return;
            }

            var freePlan = plans.FirstOrDefault(p => string.Equals(p.Name, "Free", StringComparison.OrdinalIgnoreCase));
            var selectedPlan = freePlan ?? plans.OrderBy(p => p.Price).First();

            await _subscriptionService.AttachPlanToUserAsync(notification.UserId, selectedPlan.Id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.Error("User subscription init failed", ex, logSource);
        }
    }
}
