
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Domain.Entities;
using TalkingAppMvp.APP.Subscriber.Domain.Exceptions;
using TalkingAppMvp.App.Shared.Application.Events;
using TalkingAppMvp.App.Shared.Application.Events.Envelope;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Enums;
using TalkingAppMvp.App.Shared.Application.Enums;
using TalkingAppMvp.App.Shared.Application.Providers;

namespace TalkingAppMvp.APP.Subscriber.Application.Services;

public class SubscriptionService : GenericService<Subscription>, ISubscriptionService
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly IPlanRepository _planRepository;
    

    public SubscriptionService(
        ISubscriptionRepository repository,
        IServiceContext context,
        ILogSerilog<Subscription> logger,
        IPlanRepository planRepository)
        : base(repository, context, logger)
    {
        _subscriptionRepository = repository;
        _planRepository = planRepository;
        
    }

    public async Task<Subscription?> GetUserSubscriptionAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _subscriptionRepository.GetByUserIdAsync(userId, cancellationToken);
    }

    public async Task<Subscription> UpgradeSubscriptionAsync(Guid subscriptionId, Guid newPlanId, CancellationToken cancellationToken)
    {
        Logger.Information("Upgrading subscription: {SubscriptionId} to plan: {NewPlanId}", new LogSource(nameof(SubscriptionService), nameof(UpgradeSubscriptionAsync)), subscriptionId, newPlanId);

        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId, cancellationToken, tracking: true);

            if (subscription == null)
            {
                Logger.Warning("Subscription upgrade failed: Subscription not found - {SubscriptionId}", new LogSource(nameof(SubscriptionService), nameof(UpgradeSubscriptionAsync)), subscriptionId);
                throw new SubscriptionNotFoundException(
                    $"Subscription with ID '{subscriptionId}' not found",
                    nameof(SubscriptionService),
                    nameof(UpgradeSubscriptionAsync));
            }

            var newPlan = await _planRepository.GetByIdAsync(newPlanId, cancellationToken);

            if (newPlan == null)
            {
                Logger.Warning("Subscription upgrade failed: Plan not found - {PlanId}", new LogSource(nameof(SubscriptionService), nameof(UpgradeSubscriptionAsync)), newPlanId);
                throw new PlanNotFoundException(
                    $"Plan with ID '{newPlanId}' not found",
                    nameof(SubscriptionService),
                    nameof(UpgradeSubscriptionAsync));
            }

            if (!newPlan.IsActive)
            {
                Logger.Warning("Subscription upgrade failed: Plan not active - {PlanId}", new LogSource(nameof(SubscriptionService), nameof(UpgradeSubscriptionAsync)), newPlanId);
                throw new PlanNotActiveException(
                    $"Plan '{newPlan.Name}' is not active",
                    nameof(SubscriptionService),
                    nameof(UpgradeSubscriptionAsync));
            }

            var oldPlanId = subscription.PlanId;
            var newEndDate = newPlan.IsUnlimited() ? (DateTime?)null : DateTime.UtcNow.AddDays(newPlan.DurationInDays);

            subscription.ChangePlan(newPlanId, newEndDate);
            subscription.SetAuditInfo(Context.CurrentUser.Id, isUpdate: true);

            await _subscriptionRepository.UpdateAsync(subscription, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            Logger.Information("Subscription upgraded successfully - SubscriptionId: {SubscriptionId}", new LogSource(nameof(SubscriptionService), nameof(UpgradeSubscriptionAsync)), subscription.Id);

            // Event publishing after transaction commit
            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Subscriber",
                    EntityName: nameof(Subscription),
                    EntityId: subscription.Id.ToString(),
                    Action: "UPGRADE",
                    OldValues: $"PlanId: {oldPlanId}",
                    NewValues: $"PlanId: {newPlanId}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: null,
                    UserAgent: null
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(SubscriptionService), nameof(UpgradeSubscriptionAsync)));
            }

            return subscription;
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Subscription> CancelSubscriptionAsync(Guid subscriptionId, CancellationToken cancellationToken)
    {
        Logger.Information("Canceling subscription: {SubscriptionId}", new LogSource(nameof(SubscriptionService), nameof(CancelSubscriptionAsync)), subscriptionId);

        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var subscription = await _subscriptionRepository.GetByIdAsync(subscriptionId, cancellationToken, tracking: true);

            if (subscription == null)
            {
                Logger.Warning("Subscription cancellation failed: Subscription not found - {SubscriptionId}", new LogSource(nameof(SubscriptionService), nameof(CancelSubscriptionAsync)), subscriptionId);
                throw new SubscriptionNotFoundException(
                    $"Subscription with ID '{subscriptionId}' not found",
                    nameof(SubscriptionService),
                    nameof(CancelSubscriptionAsync));
            }

            subscription.Deactivate();
            subscription.SetAuditInfo(Context.CurrentUser.Id, isUpdate: true);

            await _subscriptionRepository.UpdateAsync(subscription, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            Logger.Information("Subscription canceled successfully - SubscriptionId: {SubscriptionId}", new LogSource(nameof(SubscriptionService), nameof(CancelSubscriptionAsync)), subscription.Id);

            // Event publishing after transaction commit
            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Subscriber",
                    EntityName: nameof(Subscription),
                    EntityId: subscription.Id.ToString(),
                    Action: "CANCEL",
                    OldValues: $"IsActive: true",
                    NewValues: $"IsActive: false",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: null,
                    UserAgent: null
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(SubscriptionService), nameof(CancelSubscriptionAsync)));
            }

            return subscription;
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Subscription> AttachPlanToUserAsync(Guid userId, Guid planId, CancellationToken cancellationToken)
    {
        Logger.Information("Attaching plan {PlanId} to user: {UserId}", new LogSource(nameof(SubscriptionService), nameof(AttachPlanToUserAsync)), planId, userId);

        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var plan = await _planRepository.GetByIdAsync(planId, cancellationToken);

            if (plan == null)
            {
                Logger.Warning("Plan attachment failed: Plan not found - {PlanId}", new LogSource(nameof(SubscriptionService), nameof(AttachPlanToUserAsync)), planId);
                throw new PlanNotFoundException(
                    $"Plan with ID '{planId}' not found",
                    nameof(SubscriptionService),
                    nameof(AttachPlanToUserAsync));
            }

            var startDate = DateTime.UtcNow;
            var endDate = plan.IsUnlimited() ? (DateTime?)null : DateTime.UtcNow.AddDays(plan.DurationInDays);

            var subscription = new Subscription(userId, planId, startDate, endDate);
            subscription.SetAuditInfo(Context.CurrentUser.Id);

            await _subscriptionRepository.AddAsync(subscription, cancellationToken);

            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            Logger.Information("Plan attached successfully - SubscriptionId: {SubscriptionId}", new LogSource(nameof(SubscriptionService), nameof(AttachPlanToUserAsync)), subscription.Id);

            // Event publishing after transaction commit
            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Subscriber",
                    EntityName: nameof(Subscription),
                    EntityId: subscription.Id.ToString(),
                    Action: "CREATE",
                    OldValues: null,
                    NewValues: $"UserId: {userId}, PlanId: {planId}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: null,
                    UserAgent: null
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(SubscriptionService), nameof(AttachPlanToUserAsync)));
            }

            return subscription;
        }
        catch
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<(bool Success, int? RemainingLimit, string? ErrorMessage)> UpdateUsageAsync(
        Guid userId, 
        Guid planId, 
        UsageType usageType, 
        CancellationToken cancellationToken)
    {
        var logSource = new LogSource(nameof(SubscriptionService), nameof(UpdateUsageAsync));
        Logger.Information($"Updating usage for user: {userId}, plan: {planId}, type: {usageType}", logSource);

        await Context.UnitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var subscription = await _subscriptionRepository.GetByUserIdWithPlanAsync(userId, cancellationToken, tracking: true);

            if (subscription == null || !subscription.IsActive)
            {
                await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
                return (false, null, "No active subscription found");
            }

            if (subscription.PlanId != planId)
            {
                await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
                return (false, null, "Plan mismatch");
            }

            if (subscription.Plan == null)
            {
                await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
                return (false, null, "Plan not found");
            }

            var limits = subscription.Plan.Limits;
            bool canProceed = false;
            int? remainingLimit = null;
            string? errorMessage = null;

            // determine join limit from plan (UI and query service currently use MaxRoomParticipants)
            var joinLimit = limits?.MaxRoomParticipants ?? -1;

            switch (usageType)
            {
                case UsageType.MessageSent:
                    canProceed = subscription.CanSendMessage(limits.MaxDailyMessages);
                    if (canProceed)
                    {
                        subscription.IncrementMessageUsage();
                        remainingLimit = limits.MaxDailyMessages == -1 ? -1 : limits.MaxDailyMessages - subscription.CurrentMessageUsage;
                    }
                    else
                    {
                        errorMessage = "Daily message limit exceeded";
                    }
                    break;

                case UsageType.RoomCreated:
                    canProceed = subscription.CanCreateRoom(limits.MaxRooms);
                    if (canProceed)
                    {
                        subscription.IncrementRoomCreatedUsage();
                        remainingLimit = limits.MaxRooms == -1 ? -1 : limits.MaxRooms - subscription.CurrentRoomCreatedUsage;
                    }
                    else
                    {
                        errorMessage = "Room creation limit exceeded";
                    }
                    break;

                case UsageType.RoomJoined:
                    canProceed = subscription.CanJoinRoom(joinLimit);
                    if (canProceed)
                    {
                        subscription.IncrementJoinToRoomUsage();
                        remainingLimit = joinLimit == -1 ? -1 : joinLimit - subscription.CurrentJoinToRoomUsage;
                    }
                    else
                    {
                        errorMessage = "Room join limit exceeded";
                    }
                    break;

                default:
                    await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
                    return (false, null, "Invalid usage type");
            }

            if (!canProceed)
            {
                await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
                Logger.Warning($"Usage limit exceeded for user: {userId}, type: {usageType}", logSource);
                return (false, remainingLimit, errorMessage);
            }

            await _subscriptionRepository.UpdateAsync(subscription, cancellationToken);
            await Context.UnitOfWork.CommitTransactionAsync(cancellationToken);

            Logger.Information($"Successfully updated usage for user: {userId}", logSource);
            return (true, remainingLimit, null);
        }
        catch (Exception ex)
        {
            await Context.UnitOfWork.RollbackTransactionAsync(cancellationToken);
            Logger.Error($"Error updating usage: {ex.Message}", ex, logSource);
            throw;
        }
    }

    public async Task<int> ResetAllSubscriptionUsageAsync(CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(SubscriptionService), nameof(ResetAllSubscriptionUsageAsync));
        Logger.Information("Starting reset of all subscription usage", logSource);

        var activeSubscriptions = await _subscriptionRepository.GetAllActiveSubscriptionsAsync(cancellationToken);
        var resetCount = 0;

        foreach (var subscription in activeSubscriptions)
        {
            subscription.ResetAllUsage();
            subscription.SetAuditInfo(Guid.Empty, isUpdate: true); // System user
            await _subscriptionRepository.UpdateAsync(subscription, cancellationToken);
            resetCount++;
        }

        Logger.Information("Reset usage for {ResetCount} subscriptions", logSource, resetCount);
        return resetCount;
    }
}





