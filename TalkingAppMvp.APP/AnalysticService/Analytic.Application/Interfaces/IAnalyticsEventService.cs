using TalkingAppMvp.APP.Analytics.Application.Features.Dashboard.Responses;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;
using System.Linq.Expressions;

namespace TalkingAppMvp.APP.Analytics.Application.Interfaces;

public interface IAnalyticsEventService : IGenericService<AnalyticsEvent>
{
    Task<AnalyticsEvent> RecordEventAsync(AnalyticsEvent analyticsEvent, CancellationToken cancellationToken = default);
    Task<DashboardOverviewResponse> GetDashboardOverviewAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<IEnumerable<AnalyticsEvent>> GetByFilterAsync(Expression<Func<AnalyticsEvent, bool>> filter, CancellationToken cancellationToken = default);
}
