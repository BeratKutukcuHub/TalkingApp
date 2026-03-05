using MediatR;
using TalkingAppMvp.APP.Analytics.Application.Features.Dashboard.Queries_Commands;
using TalkingAppMvp.APP.Analytics.Application.Features.Dashboard.Responses;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Analytics.Application.Features.Dashboard.Handlers;

public class GetDashboardOverviewQueryHandler : IRequestHandler<GetDashboardOverviewQuery, DashboardOverviewResponse>
{
    private readonly IAnalyticsEventService _analyticsEventService;
    private readonly ILogSerilog<GetDashboardOverviewQueryHandler> _logger;

    public GetDashboardOverviewQueryHandler(
        IAnalyticsEventService analyticsEventService,
        ILogSerilog<GetDashboardOverviewQueryHandler> logger)
    {
        _analyticsEventService = analyticsEventService;
        _logger = logger;
    }

    public async Task<DashboardOverviewResponse> Handle(GetDashboardOverviewQuery request, CancellationToken cancellationToken)
    {
        var logSource = new LogSource(nameof(GetDashboardOverviewQueryHandler), nameof(Handle));

        _logger.Information($"Getting dashboard overview from {request.From:yyyy-MM-dd} to {request.To:yyyy-MM-dd}", logSource);

        var response = await _analyticsEventService.GetDashboardOverviewAsync(request.From, request.To, cancellationToken);

        _logger.Information($"Successfully retrieved dashboard overview", logSource);

        return response;
    }
}
