
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Domain.Entities;
using TalkingAppMvp.APP.Subscriber.Domain.Exceptions;
using TalkingAppMvp.APP.Subscriber.Domain.ValueObjects;
using TalkingAppMvp.App.Shared.Application.Events;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Subscriber.Application.Services;

public class PlanService : GenericService<Plan>, IPlanService
{
    private readonly IPlanRepository _planRepository;
    

    public PlanService(
        IPlanRepository repository,
        IServiceContext context,
        ILogSerilog<Plan> logger)
        : base(repository, context, logger)
    {
        _planRepository = repository;
        
    }

    public async Task<Plan> CreatePlanAsync(
        string name,
        string description,
        decimal price,
        int durationInDays,
        PlanLimits limits,
        CancellationToken cancellationToken)
    {
        Logger.Information("Creating plan: {PlanName}", new LogSource(nameof(PlanService), nameof(CreatePlanAsync)), name);

        if (await _planRepository.ExistsByNameAsync(name, cancellationToken))
        {
            Logger.Warning("Plan creation failed: Plan name already exists - {PlanName}", new LogSource(nameof(PlanService), nameof(CreatePlanAsync)), name);
            throw new DuplicatePlanException(
                $"Plan with name '{name}' already exists",
                nameof(PlanService),
                nameof(CreatePlanAsync));
        }

        try
        {
            var plan = new Plan(name, description, price, durationInDays, limits);
            plan.SetAuditInfo(Context.CurrentUser.Id);

            await _planRepository.AddAsync(plan, cancellationToken);

            Logger.Information("Plan created successfully - PlanId: {PlanId}, Name: {PlanName}", new LogSource(nameof(PlanService), nameof(CreatePlanAsync)), plan.Id, plan.Name);

            // Event publishing after successful creation
            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Subscriber",
                    EntityName: nameof(Plan),
                    EntityId: plan.Id.ToString(),
                    Action: "CREATE",
                    OldValues: null,
                    NewValues: $"Name: {name}, Price: {price}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: null,
                    UserAgent: null
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(PlanService), nameof(CreatePlanAsync)));
            }

            return plan;
        }
        catch
        {
            throw;
        }
    }

    public async Task<Plan> UpdatePlanAsync(
        Guid planId,
        string name,
        string description,
        decimal price,
        int durationInDays,
        PlanLimits limits,
        CancellationToken cancellationToken)
    {
        Logger.Information("Updating plan: {PlanId}", new LogSource(nameof(PlanService), nameof(UpdatePlanAsync)), planId);

        try
        {
            var plan = await _planRepository.GetByIdAsync(planId, cancellationToken, tracking: true);

            if (plan == null)
            {
                Logger.Warning("Plan update failed: Plan not found - {PlanId}", new LogSource(nameof(PlanService), nameof(UpdatePlanAsync)), planId);
                throw new PlanNotFoundException(
                    $"Plan with ID '{planId}' not found",
                    nameof(PlanService),
                    nameof(UpdatePlanAsync));
            }

            if (plan.Name != name && await _planRepository.ExistsByNameAsync(name, cancellationToken))
            {
                Logger.Warning("Plan update failed: Plan name already exists - {PlanName}", new LogSource(nameof(PlanService), nameof(UpdatePlanAsync)), name);
                throw new DuplicatePlanException(
                    $"Plan with name '{name}' already exists",
                    nameof(PlanService),
                    nameof(UpdatePlanAsync));
            }

            plan.UpdateDetails(name, description, price, durationInDays, limits);
            plan.SetAuditInfo(Context.CurrentUser.Id, isUpdate: true);

            await _planRepository.UpdateAsync(plan, cancellationToken);

            Logger.Information("Plan updated successfully - PlanId: {PlanId}", new LogSource(nameof(PlanService), nameof(UpdatePlanAsync)), plan.Id);

            // Event publishing after successful update
            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Subscriber",
                    EntityName: nameof(Plan),
                    EntityId: plan.Id.ToString(),
                    Action: "UPDATE",
                    OldValues: null,
                    NewValues: $"Name: {name}, Price: {price}",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: null,
                    UserAgent: null
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(PlanService), nameof(UpdatePlanAsync)));
            }

            return plan;
        }
        catch
        {
            throw;
        }
    }

    public async Task<Plan> ActivatePlanAsync(Guid planId, CancellationToken cancellationToken)
    {
        Logger.Information("Activating plan: {PlanId}", new LogSource(nameof(PlanService), nameof(ActivatePlanAsync)), planId);

        try
        {
            var plan = await _planRepository.GetByIdAsync(planId, cancellationToken, tracking: true);

            if (plan == null)
            {
                Logger.Warning("Plan activation failed: Plan not found - {PlanId}", new LogSource(nameof(PlanService), nameof(ActivatePlanAsync)), planId);
                throw new PlanNotFoundException(
                    $"Plan with ID '{planId}' not found",
                    nameof(PlanService),
                    nameof(ActivatePlanAsync));
            }

            plan.Activate();
            plan.SetAuditInfo(Context.CurrentUser.Id, isUpdate: true);

            await _planRepository.UpdateAsync(plan, cancellationToken);

            Logger.Information("Plan activated successfully - PlanId: {PlanId}", new LogSource(nameof(PlanService), nameof(ActivatePlanAsync)), plan.Id);

            // Event publishing after successful activation
            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Subscriber",
                    EntityName: nameof(Plan),
                    EntityId: plan.Id.ToString(),
                    Action: "ACTIVATE",
                    OldValues: $"IsActive: false",
                    NewValues: $"IsActive: true",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: null,
                    UserAgent: null
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(PlanService), nameof(ActivatePlanAsync)));
            }

            return plan;
        }
        catch
        {
            throw;
        }
    }

    public async Task<Plan> DeactivatePlanAsync(Guid planId, CancellationToken cancellationToken)
    {
        Logger.Information("Deactivating plan: {PlanId}", new LogSource(nameof(PlanService), nameof(DeactivatePlanAsync)), planId);

        try
        {
            var plan = await _planRepository.GetByIdAsync(planId, cancellationToken, tracking: true);

            if (plan == null)
            {
                Logger.Warning("Plan deactivation failed: Plan not found - {PlanId}", new LogSource(nameof(PlanService), nameof(DeactivatePlanAsync)), planId);
                throw new PlanNotFoundException(
                    $"Plan with ID '{planId}' not found",
                    nameof(PlanService),
                    nameof(DeactivatePlanAsync));
            }

            plan.Deactivate();
            plan.SetAuditInfo(Context.CurrentUser.Id, isUpdate: true);

            await _planRepository.UpdateAsync(plan, cancellationToken);

            Logger.Information("Plan deactivated successfully - PlanId: {PlanId}", new LogSource(nameof(PlanService), nameof(DeactivatePlanAsync)), plan.Id);

            // Event publishing after successful deactivation
            try
            {
                await Context.MessageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Subscriber",
                    EntityName: nameof(Plan),
                    EntityId: plan.Id.ToString(),
                    Action: "DEACTIVATE",
                    OldValues: $"IsActive: true",
                    NewValues: $"IsActive: false",
                    UserId: Context.CurrentUser.Id,
                    IpAddress: null,
                    UserAgent: null
                ), cancellationToken);
            }
            catch (Exception eventEx)
            {
                Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(PlanService), nameof(DeactivatePlanAsync)));
            }

            return plan;
        }
        catch
        {
            throw;
        }
    }

    public async Task<List<Plan>> GetAllActivePlansAsync(CancellationToken cancellationToken)
    {
        return await _planRepository.GetAllActiveAsync(cancellationToken);
    }

    public async Task<List<Plan>> GetActivePlansAsync(CancellationToken cancellationToken)
    {
        return await GetAllActivePlansAsync(cancellationToken);
    }
}





