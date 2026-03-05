using MediatR;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Report.Application.Features.Report.Responses;
using TalkingAppMvp.APP.Report.Domain.Enums;

namespace TalkingAppMvp.APP.Report.Application.Features.Report.Queries_Commands;

public class GenerateReportCommand : IRequest<ResponseType<GenerateReportResponse>>
{
    public ReportType Type { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Dictionary<string, string> Filters { get; set; } = new();
    public Guid RequestedByUserId { get; set; }
}





