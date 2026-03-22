using System.Text.Json;

using TalkingAppMvp.APP.Report.Application.Interfaces;
using TalkingAppMvp.APP.Report.Domain.Enums;
using TalkingAppMvp.APP.Report.Domain.ValueObjects;
using TalkingAppMvp.App.Shared.Application.Events;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Services;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Report.Application.Services;

public class ReportService : GenericService<Domain.Entities.Report>, IReportService
{
    private readonly IReportRepository _reportRepository;
    

    public ReportService(
        IReportRepository repository,
        IServiceContext context,
        ILogSerilog<Domain.Entities.Report> logger)
        : base(repository, context, logger)
    {
        _reportRepository = repository;
        
    }

    public async Task<Domain.Entities.Report> GenerateReportAsync(
        ReportType type,
        DateTime startDate,
        DateTime endDate,
        Guid requestedByUserId,
        Dictionary<string, string> filters,
        CancellationToken cancellationToken)
    {
        Logger.Information("Generating {ReportType} report for user: {UserId}", new LogSource(nameof(ReportService), nameof(GenerateReportAsync)), type, requestedByUserId);

        var dateRange = new DateRange(startDate, endDate);
        var title = $"{type} Report - {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}";

        var report = new Domain.Entities.Report(
            title,
            type,
            dateRange,
            requestedByUserId,
            JsonSerializer.Serialize(filters));

        await _reportRepository.AddAsync(report, cancellationToken);

        Logger.Information("Report {ReportId} generated successfully", new LogSource(nameof(ReportService), nameof(GenerateReportAsync)), report.Id);

        // Event publishing after successful creation
        try
        {
            await Context.MessageBus.PublishAsync(new AuditLogEvent(
                ServiceType: "Report",
                EntityName: nameof(Domain.Entities.Report),
                EntityId: report.Id.ToString(),
                Action: "Create",
                OldValues: null,
                NewValues: null,
                UserId: Context.CurrentUser.Id,
                IpAddress: null,
                UserAgent: null
            ), cancellationToken);
        }
        catch (Exception eventEx)
        {
            Logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, new LogSource(nameof(ReportService), nameof(GenerateReportAsync)));
        }

        return report;
    }
}
