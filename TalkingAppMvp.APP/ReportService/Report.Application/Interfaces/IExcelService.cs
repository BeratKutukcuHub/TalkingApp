using TalkingAppMvp.APP.Report.Application.DTOs;
using TalkingAppMvp.App.Shared.Application.Events.Message;

namespace TalkingAppMvp.APP.Report.Application.Interfaces;

public interface IExcelService
{
    Task<byte[]> GenerateExcelAsync(ExportDataDto data, CancellationToken cancellationToken);
    Task<byte[]> GenerateMultiSheetExcelAsync(Dictionary<string, ExportDataDto> sheets, CancellationToken cancellationToken);
    Task<byte[]> GenerateSalesReportAsync(SalesReportEvent salesData, CancellationToken cancellationToken);
}




