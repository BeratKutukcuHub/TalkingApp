using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Report.Domain.Entities;
using TalkingAppMvp.APP.Report.Domain.Enums;

namespace TalkingAppMvp.APP.Report.Application.Interfaces;

public interface IReportRepository : IGenericRepository<Domain.Entities.Report>
{
    Task<List<Domain.Entities.Report>> GetReportsByUserAsync(Guid userId, CancellationToken cancellationToken);
    Task<List<Domain.Entities.Report>> GetReportsByTypeAsync(ReportType type, CancellationToken cancellationToken);
    Task<List<Domain.Entities.Report>> GetPendingReportsAsync(CancellationToken cancellationToken);
    Task<Domain.Entities.Report?> GetByDateAsync(DateTime date, CancellationToken cancellationToken = default);
}




