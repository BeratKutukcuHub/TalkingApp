using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.APP.Analytics.Application.DTOs;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.APP.Analytics.Infrastructure.Persistence;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;

namespace TalkingAppMvp.APP.Analytics.Infrastructure.Repositories;

public class AnalyticsEventRepository : GenericRepository<AnalyticsEvent, AnalyticsDbContext>, IAnalyticsEventRepository
{
    public AnalyticsEventRepository(AnalyticsDbContext context) : base(context)
    {
    }

    public IQueryable<AnalyticsEvent> GetQueryable()
    {
        return Database.Set<AnalyticsEvent>().AsQueryable();
    }

    public async Task<List<AnalyticsEvent>> GetEventsByTypeAsync(string eventType, CancellationToken cancellationToken)
    {
        return await Database.Set<AnalyticsEvent>()
            .Where(e => e.EventType == eventType)
            .OrderByDescending(e => e.Timestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AnalyticsEvent>> GetEventsByUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await Database.Set<AnalyticsEvent>()
            .Where(e => e.UserId == userId)
            .OrderByDescending(e => e.Timestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<AnalyticsEvent>> GetEventsByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        return await Database.Set<AnalyticsEvent>()
            .Where(e => e.Timestamp >= startDate && e.Timestamp <= endDate)
            .OrderByDescending(e => e.Timestamp)
            .ToListAsync(cancellationToken);
    }

    public async Task<DashboardMetricsDto> GetDashboardMetricsAsync(DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken)
    {
        var query = Database.Set<AnalyticsEvent>().AsQueryable();

        if (startDate.HasValue && endDate.HasValue)
        {
            query = query.Where(e => e.Timestamp >= startDate.Value && e.Timestamp <= endDate.Value);
        }

        var totalUsers = await query
            .Where(e => e.EventType == "UserRegistered")
            .CountAsync(cancellationToken);

        var totalOrders = await query
            .Where(e => e.EventType == "OrderCompleted")
            .CountAsync(cancellationToken);

        var totalRevenue = await query
            .Where(e => e.EventType == "OrderCompleted" && e.Amount.HasValue)
            .SumAsync(e => e.Amount ?? 0, cancellationToken);

        var eventCountsByType = await query
            .GroupBy(e => e.EventType)
            .Select(g => new { EventType = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.EventType, x => x.Count, cancellationToken);

        return new DashboardMetricsDto
        {
            TotalUsers = totalUsers,
            TotalOrders = totalOrders,
            TotalRevenue = totalRevenue,
            EventCountsByType = eventCountsByType
        };
    }

    public async Task<List<TimeBasedMetricsDto>> GetTimeBasedMetricsAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        var events = await Database.Set<AnalyticsEvent>()
            .Where(e => e.Timestamp >= startDate && e.Timestamp <= endDate)
            .ToListAsync(cancellationToken);

        var groupedMetrics = events
            .GroupBy(e => e.Timestamp.Date)
            .Select(g => new TimeBasedMetricsDto
            {
                Date = g.Key,
                EventCount = g.Count(),
                Revenue = g.Where(e => e.Amount.HasValue).Sum(e => e.Amount ?? 0)
            })
            .OrderBy(m => m.Date)
            .ToList();

        return groupedMetrics;
    }
}
