using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Report.Application.Interfaces;
using TalkingAppMvp.APP.Report.Domain.Enums;
using TalkingAppMvp.APP.ContextService.Persistence;

namespace TalkingAppMvp.APP.Report.Infrastructure.Repositories;

public class ReportRepository : GenericRepository<Domain.Entities.Report, BaseDatabaseContext>, IReportRepository
{
    public ReportRepository(BaseDatabaseContext context) : base(context)
    {
    }

    public async Task<List<Domain.Entities.Report>> GetReportsByUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await Database.Reports
            .AsNoTracking()
            .Where(r => r.RequestedByUserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Domain.Entities.Report>> GetReportsByTypeAsync(ReportType type, CancellationToken cancellationToken)
    {
        return await Database.Reports
            .AsNoTracking()
            .Where(r => r.Type == type)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Domain.Entities.Report>> GetPendingReportsAsync(CancellationToken cancellationToken)
    {
        return await Database.Reports
            .AsNoTracking()
            .Where(r => r.Status == ReportStatus.Pending)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Domain.Entities.Report?> GetByDateAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        return await Database.Reports
            .AsNoTracking()
            .Where(r => r.CreatedAt.Date == date.Date && r.Type == ReportType.SalesReport)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
