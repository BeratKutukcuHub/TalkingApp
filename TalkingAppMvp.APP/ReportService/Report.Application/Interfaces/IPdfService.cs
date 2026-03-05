using TalkingAppMvp.APP.Report.Application.DTOs;
using TalkingAppMvp.App.Shared.Application.Events.Message;

namespace TalkingAppMvp.APP.Report.Application.Interfaces;

public interface IPdfService
{
    Task<byte[]> GenerateReportPdfAsync(ReportDataDto data, CancellationToken cancellationToken);
    Task<byte[]> GenerateSalesReportAsync(SalesReportEvent salesData, CancellationToken cancellationToken);
}