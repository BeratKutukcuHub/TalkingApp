using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;

namespace TalkingAppMvp.APP.Subscriber.Application.Jobs;

public class MonthlyUsageResetJob : IJob
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly ILogSerilog<MonthlyUsageResetJob> _logger;
    private readonly IServiceContext _context;

    public MonthlyUsageResetJob(
        ISubscriptionService subscriptionService,
        ILogSerilog<MonthlyUsageResetJob> logger,
        IServiceContext context)
    {
        _subscriptionService = subscriptionService;
        _logger = logger;
        _context = context;
    }

    public async Task WorkAsync()
    {
        var logSource = new LogSource(nameof(MonthlyUsageResetJob), nameof(WorkAsync));
        _logger.Information("Starting monthly usage reset job", logSource);

        try
        {
            // Use explicit transaction for bulk operation to ensure atomicity
            await _context.UnitOfWork.BeginTransactionAsync();

            var resetCount = await _subscriptionService.ResetAllSubscriptionUsageAsync();

            await _context.UnitOfWork.CommitTransactionAsync();

            _logger.Information("Monthly usage reset completed successfully - Reset {ResetCount} subscriptions", 
                logSource, resetCount);
        }
        catch (Exception ex)
        {
            await _context.UnitOfWork.RollbackTransactionAsync();
            _logger.Error("Monthly usage reset job failed", ex, logSource);
            throw;
        }
    }
}