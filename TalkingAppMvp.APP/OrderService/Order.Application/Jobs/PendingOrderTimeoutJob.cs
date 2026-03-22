using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Order.Application.Interfaces;
using TalkingAppMvp.APP.Order.Domain.Enums;

namespace TalkingAppMvp.APP.Order.Application.Jobs;

public class PendingOrderTimeoutJob : IJob
{
    private readonly IOrderService _orderService;
    private readonly ILogSerilog<PendingOrderTimeoutJob> _logger;
    private readonly IServiceContext _context;

    public PendingOrderTimeoutJob(
        IOrderService orderService,
        ILogSerilog<PendingOrderTimeoutJob> logger,
        IServiceContext context)
    {
        _orderService = orderService;
        _logger = logger;
        _context = context;
    }

    public async Task WorkAsync()
    {
        var logSource = new LogSource(nameof(PendingOrderTimeoutJob), nameof(WorkAsync));
        _logger.Information("Starting pending order timeout job", logSource);

        var timeoutThreshold = DateTime.UtcNow.AddMinutes(-15);
        var expiredOrders = await _orderService.GetExpiredPendingOrdersAsync(timeoutThreshold);

        foreach (var order in expiredOrders)
        {
            await _orderService.UpdateOrderStatusAsync(order.Id, OrderStatus.Failed, CancellationToken.None);
            _logger.Information($"Order {order.Id} marked as failed due to timeout", logSource);
        }

        _logger.Information($"Pending order timeout job completed. Processed {expiredOrders.Count} expired orders", logSource);
    }
}