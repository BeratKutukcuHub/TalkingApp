using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Linq.Expressions;
using TalkingAppMvp.APP.Analytics.Application.Features.Dashboard.Responses;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Providers;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Analytics.Application.Services;

public class AnalyticsEventService : GenericService<AnalyticsEvent>, IAnalyticsEventService
{
    private readonly IAnalyticsEventRepository _repository;

    public AnalyticsEventService(
        IAnalyticsEventRepository repository,
        IServiceContext context,
        ILogSerilog<AnalyticsEvent> logger)
        : base(repository, context, logger)
    {
        _repository = repository;
    }

    public async Task<AnalyticsEvent> RecordEventAsync(AnalyticsEvent analyticsEvent, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(AnalyticsEventService), nameof(RecordEventAsync));
        
        Logger.Information($"Recording analytics event: {analyticsEvent.EventType}, CorrelationId: {analyticsEvent.CorrelationId}", logSource);

        await _repository.AddAsync(analyticsEvent, cancellationToken);
        await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

        Logger.Information($"Successfully recorded analytics event: {analyticsEvent.EventType}, ID: {analyticsEvent.Id}, CorrelationId: {analyticsEvent.CorrelationId}", logSource);

        return analyticsEvent;
    }

    public async Task<IEnumerable<AnalyticsEvent>> GetByFilterAsync(Expression<Func<AnalyticsEvent, bool>> filter, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(AnalyticsEventService), nameof(GetByFilterAsync));
        
        Logger.Information("Retrieving analytics events by filter", logSource);

        var events = await _repository.GetQueryable()
            .Where(filter)
            .ToListAsync(cancellationToken);

        Logger.Information($"Retrieved {events.Count} analytics events", logSource);

        return events;
    }

    public async Task<DashboardOverviewResponse> GetDashboardOverviewAsync(DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(AnalyticsEventService), nameof(GetDashboardOverviewAsync));
        
        Logger.Information($"Calculating dashboard metrics from {from:yyyy-MM-dd} to {to:yyyy-MM-dd}", logSource);

        var query = _repository.GetQueryable();
        var currentPeriodEvents = await query
            .Where(e => e.Timestamp >= from && e.Timestamp <= to)
            .ToListAsync(cancellationToken);

        var periodDuration = (to - from).TotalDays;
        var previousFrom = from.AddDays(-periodDuration);
        var previousTo = from.AddSeconds(-1);

        var previousPeriodEvents = await query
            .Where(e => e.Timestamp >= previousFrom && e.Timestamp <= previousTo)
            .ToListAsync(cancellationToken);

        var activeUsers = currentPeriodEvents
            .Where(e => e.EventType == "UserLogin")
            .Select(e => e.UserId)
            .Distinct()
            .Count();

        var previousActiveUsers = previousPeriodEvents
            .Where(e => e.EventType == "UserLogin")
            .Select(e => e.UserId)
            .Distinct()
            .Count();

        var dailyMessages = currentPeriodEvents
            .Count(e => e.EventType == "SentMessage");

        var previousDailyMessages = previousPeriodEvents
            .Count(e => e.EventType == "SentMessage");

        var roomEngagement = currentPeriodEvents
            .Count(e => e.EventType == "RoomEngagement");

        var previousRoomEngagement = previousPeriodEvents
            .Count(e => e.EventType == "RoomEngagement");

        var aiRequests = currentPeriodEvents
            .Count(e => e.EventType == "AISuggested");

        var previousAiRequests = previousPeriodEvents
            .Count(e => e.EventType == "AISuggested");

        var messageTrend = currentPeriodEvents
            .Where(e => e.EventType == "SentMessage")
            .GroupBy(e => e.Timestamp.Date)
            .Select(g => new TrendItem
            {
                Day = GetTurkishDayName(g.Key.DayOfWeek),
                Value = g.Count()
            })
            .ToList();

        var activeTrend = currentPeriodEvents
            .Where(e => e.EventType == "UserLogin")
            .GroupBy(e => new { e.Timestamp.Year, e.Timestamp.Month })
            .Select(g => new TrendItem
            {
                Month = GetTurkishMonthName(g.Key.Month),
                Value = g.Select(e => e.UserId).Distinct().Count()
            })
            .ToList();

        var response = new DashboardOverviewResponse
        {
            Kpis = new List<KpiItem>
            {
                new KpiItem
                {
                    Key = "activeUsers",
                    Label = "Aktif Kullanici",
                    Value = activeUsers,
                    DeltaPct = CalculateDeltaPct(activeUsers, previousActiveUsers)
                },
                new KpiItem
                {
                    Key = "dailyMessages",
                    Label = "Gunluk Mesaj",
                    Value = dailyMessages,
                    DeltaPct = CalculateDeltaPct(dailyMessages, previousDailyMessages)
                },
                new KpiItem
                {
                    Key = "roomEngagement",
                    Label = "Oda Etkilesimi",
                    Value = roomEngagement,
                    DeltaPct = CalculateDeltaPct(roomEngagement, previousRoomEngagement)
                },
                new KpiItem
                {
                    Key = "aiRequests",
                    Label = "AI Istek",
                    Value = aiRequests,
                    DeltaPct = CalculateDeltaPct(aiRequests, previousAiRequests)
                }
            },
            MessageTrend = messageTrend,
            ActiveTrend = activeTrend
        };

        Logger.Information($"Successfully calculated dashboard metrics", logSource);

        return response;
    }

    private double CalculateDeltaPct(int current, int previous)
    {
        if (previous == 0)
            return current > 0 ? 100.0 : 0.0;

        return Math.Round(((double)(current - previous) / previous) * 100, 1);
    }

    private string GetTurkishDayName(DayOfWeek dayOfWeek)
    {
        return dayOfWeek switch
        {
            DayOfWeek.Monday => "Pzt",
            DayOfWeek.Tuesday => "Sal",
            DayOfWeek.Wednesday => "Car",
            DayOfWeek.Thursday => "Per",
            DayOfWeek.Friday => "Cum",
            DayOfWeek.Saturday => "Cmt",
            DayOfWeek.Sunday => "Paz",
            _ => ""
        };
    }

    private string GetTurkishMonthName(int month)
    {
        return month switch
        {
            1 => "Oca",
            2 => "Sub",
            3 => "Mar",
            4 => "Nis",
            5 => "May",
            6 => "Haz",
            7 => "Tem",
            8 => "Agu",
            9 => "Eyl",
            10 => "Eki",
            11 => "Kas",
            12 => "Ara",
            _ => ""
        };
    }
}
