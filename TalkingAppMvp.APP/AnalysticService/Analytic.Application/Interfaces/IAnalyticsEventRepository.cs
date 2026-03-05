using TalkingAppMvp.APP.Analytics.Application.DTOs;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Analytics.Application.Interfaces;

public interface IAnalyticsEventRepository : IGenericRepository<AnalyticsEvent>
{
    IQueryable<AnalyticsEvent> GetQueryable();
    Task<List<AnalyticsEvent>> GetEventsByTypeAsync(string eventType, CancellationToken cancellationToken);
    Task<List<AnalyticsEvent>> GetEventsByUserAsync(Guid userId, CancellationToken cancellationToken);
    Task<List<AnalyticsEvent>> GetEventsByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken);
    Task<DashboardMetricsDto> GetDashboardMetricsAsync(DateTime? startDate, DateTime? endDate, CancellationToken cancellationToken);
    Task<List<TimeBasedMetricsDto>> GetTimeBasedMetricsAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken);
}
