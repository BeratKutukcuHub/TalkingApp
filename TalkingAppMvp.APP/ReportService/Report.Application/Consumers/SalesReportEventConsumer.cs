using MassTransit;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Report.Application.Interfaces;
using TalkingAppMvp.APP.Report.Domain.Entities;
using TalkingAppMvp.APP.Report.Domain.Enums;
using TalkingAppMvp.APP.Report.Domain.ValueObjects;
using System.Text.Json;

namespace TalkingAppMvp.APP.Report.Application.Consumers;

public class SalesReportEventConsumer : IConsumer<SalesReportEvent>
{
    private readonly IReportService _reportService;
    private readonly IExcelService _excelService;
    private readonly IPdfService _pdfService;
    private readonly IFileStorageService _fileStorageService;
    private readonly ILogSerilog<SalesReportEventConsumer> _logger;

    public SalesReportEventConsumer(
        IReportService reportService,
        IExcelService excelService,
        IPdfService pdfService,
        IFileStorageService fileStorageService,
        ILogSerilog<SalesReportEventConsumer> logger)
    {
        _reportService = reportService;
        _excelService = excelService;
        _pdfService = pdfService;
        _fileStorageService = fileStorageService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<SalesReportEvent> context)
    {
        var salesReportEvent = context.Message;
        var logSource = new LogSource(nameof(SalesReportEventConsumer), nameof(Consume));

        try
        {
            var dateRange = new DateRange(salesReportEvent.StartDate, salesReportEvent.EndDate);
            var parametersJson = JsonSerializer.Serialize(new
            {
                TotalRevenue = salesReportEvent.TotalRevenue,
                SalesData = salesReportEvent.SalesData,
                GeneratedAt = salesReportEvent.GeneratedAt
            });

            var report = new Report.Domain.Entities.Report(
                $"Sales Report ({salesReportEvent.StartDate:yyyy-MM-dd} to {salesReportEvent.EndDate:yyyy-MM-dd})",
                ReportType.SalesReport,
                dateRange,
                salesReportEvent.UserId,
                parametersJson
            );

            report.MarkAsProcessing();

            var excelData = await _excelService.GenerateSalesReportAsync(salesReportEvent, context.CancellationToken);
            var excelFileName = $"sales-report-{salesReportEvent.StartDate:yyyy-MM-dd}-to-{salesReportEvent.EndDate:yyyy-MM-dd}.xlsx";
            var excelMetadata = await _fileStorageService.StoreFileAsync(
                excelData,
                excelFileName,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                context.CancellationToken
            );

            var pdfData = await _pdfService.GenerateSalesReportAsync(salesReportEvent, context.CancellationToken);
            var pdfFileName = $"sales-report-{salesReportEvent.StartDate:yyyy-MM-dd}-to-{salesReportEvent.EndDate:yyyy-MM-dd}.pdf";
            var pdfMetadata = await _fileStorageService.StoreFileAsync(
                pdfData,
                pdfFileName,
                "application/pdf",
                context.CancellationToken
            );

            report.MarkAsCompletedWithFiles(pdfMetadata.FilePath, excelMetadata.FilePath);

            await _reportService.AddAsync(report, context.CancellationToken);

            _logger.Information(
                "Successfully processed SalesReportEvent. Report saved with ID: {ReportId}",
                logSource, report.Id
            );
        }
        catch (Exception ex)
        {
            _logger.Error(
                "Failed to process SalesReportEvent for period {StartDate} to {EndDate}",
                ex, logSource, salesReportEvent.StartDate, salesReportEvent.EndDate
            );
            throw;
        }
    }
}