using TalkingAppMvp.APP.Report.Domain.Enums;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Report.Application.Interfaces;

public interface IReportService : IGenericService<Domain.Entities.Report>
{
    Task<Domain.Entities.Report> GenerateReportAsync(
        ReportType type,
        DateTime startDate,
        DateTime endDate,
        Guid requestedByUserId,
        Dictionary<string, string> filters,
        CancellationToken cancellationToken);
}