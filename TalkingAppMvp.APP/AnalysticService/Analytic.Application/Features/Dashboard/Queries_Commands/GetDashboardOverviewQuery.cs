using MediatR;
using TalkingAppMvp.APP.Analytics.Application.Features.Dashboard.Responses;

namespace TalkingAppMvp.APP.Analytics.Application.Features.Dashboard.Queries_Commands;

public sealed record GetDashboardOverviewQuery(DateTime From, DateTime To) : IRequest<DashboardOverviewResponse>;
