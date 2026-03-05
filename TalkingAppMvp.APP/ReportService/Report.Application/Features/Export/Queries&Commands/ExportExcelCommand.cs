using MediatR;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Report.Application.Features.Export.Responses;

namespace TalkingAppMvp.APP.Report.Application.Features.Export.Queries_Commands;

public class ExportExcelCommand : IRequest<ResponseType<ExportExcelResponse>>
{
    public string ExportType { get; set; } = string.Empty;
    public Dictionary<string, object> Parameters { get; set; } = new();
    public Guid RequestedByUserId { get; set; }
}





