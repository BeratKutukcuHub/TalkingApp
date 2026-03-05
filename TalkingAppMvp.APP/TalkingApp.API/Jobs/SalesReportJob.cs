using MassTransit;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.TalkingApp.API.Jobs;

public class SalesReportJob
{
    private readonly IAnalyticsEventService _analyticsEventService;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogSerilog<SalesReportJob> _logger;

    public SalesReportJob(
        IAnalyticsEventService analyticsEventService,
        IPublishEndpoint publishEndpoint,
        ILogSerilog<SalesReportJob> logger)
    {
        _analyticsEventService = analyticsEventService;
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task GenerateMonthlySalesReportAsync()
    {
        var logSource = new LogSource(nameof(SalesReportJob), nameof(GenerateMonthlySalesReportAsync));

        try
        {
            var endDate = DateTime.UtcNow.Date;
            var startDate = endDate.AddDays(-30);

            _logger.Information("Starting monthly sales report generation for period {StartDate} - {EndDate}",
                logSource, startDate, endDate);

            var planPurchasedEvents = await _analyticsEventService.GetByFilterAsync(
                e => e.EventType == "PlanPurchased" &&
                     e.Timestamp >= startDate &&
                     e.Timestamp <= endDate);

            if (!planPurchasedEvents.Any())
            {
                _logger.Information("No plan purchased events found for the period", logSource);
                return;
            }

            var salesData = planPurchasedEvents
                .GroupBy(e => e.Metadata?.TryGetValue("PlanName", out var planName) == true
                    ? planName
                    : "Unknown Plan")
                .Select(g => new PlanSalesData(
                    PlanName: g.Key,
                    TotalSales: g.Count(),
                    Revenue: g.Sum(e => e.Amount ?? 0),
                    Date: DateTime.UtcNow.Date
                ))
                .ToList();

            var totalRevenue = salesData.Sum(s => s.Revenue);

            var salesReportEvent = new SalesReportEvent(
                Id: Guid.NewGuid(),
                UserId: Guid.Empty, 
                StartDate: startDate,
                EndDate: endDate,
                TotalRevenue: totalRevenue,
                SalesData: salesData,
                GeneratedAt: DateTime.UtcNow
            );

            await _publishEndpoint.Publish(salesReportEvent);

            _logger.Information("Successfully published sales report event with {PlanCount} plans and total revenue {TotalRevenue}",
                logSource, salesData.Count, totalRevenue);
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to generate monthly sales report", ex, logSource);
            throw;
        }
    }
}