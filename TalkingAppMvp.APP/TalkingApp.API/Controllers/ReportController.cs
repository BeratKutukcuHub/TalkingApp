using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TalkingAppMvp.APP.Report.Application.Interfaces;
using TalkingAppMvp.APP.TalkingApp.API.Extensions;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain.Exceptions;
using TalkingAppMvp.APP.Report.Domain.Enums;

namespace TalkingAppMvp.APP.TalkingApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportController : ControllerBase
{
    private readonly IFileStorageService _fileStorageService;
    private readonly IReportService _reportService;

    public ReportController(
        IFileStorageService fileStorageService,
        IReportService reportService)
    {
        _fileStorageService = fileStorageService;
        _reportService = reportService;
    }

    [HttpGet("sales/pdf")]
    public async Task<IActionResult> GetSalesPdfReport([FromQuery] DateTime date, CancellationToken cancellationToken = default)
    {
        try
        {
            var endDate = date.Date;
            var startDate = endDate.AddDays(-30);

            var reports = await _reportService.GetAllAsync(cancellationToken);
            var salesReport = reports.FirstOrDefault(r =>
                r.Type == ReportType.SalesReport &&
                r.DateRange.StartDate.Date == startDate.Date &&
                r.DateRange.EndDate.Date == endDate.Date);

            if (salesReport == null || string.IsNullOrEmpty(salesReport.PdfFilePath))
            {
                var notFoundResponse = new ResponseType<object>
                {
                    StatusCode = 400,
                    Code = "REPORT_NOT_FOUND",
                    Errors = new Dictionary<string, string> { { "Date", "PDF sales report not found for the specified date" } }
                };
                return await this.ToDynamicResponse(notFoundResponse);
            }

            if (!System.IO.File.Exists(salesReport.PdfFilePath))
            {
                var fileNotFoundResponse = new ResponseType<object>
                {
                    StatusCode = 400,
                    Code = "FILE_NOT_FOUND",
                    Errors = new Dictionary<string, string> { { "File", "PDF file not found on disk" } }
                };
                return await this.ToDynamicResponse(fileNotFoundResponse);
            }

            var fileContent = await _fileStorageService.RetrieveFileAsync(salesReport.PdfFilePath, cancellationToken);

            Response.StatusCode = 203;
            return File(fileContent, "application/pdf", $"sales-report-{startDate:yyyy-MM-dd}-to-{endDate:yyyy-MM-dd}.pdf");
        }
        catch (Exception ex)
        {
            var errorResponse = new ResponseType<object>
            {
                StatusCode = 400,
                Code = "ERROR_RETRIEVING_REPORT",
                Errors = new Dictionary<string, string> { { "Error", ex.Message } }
            };
            return await this.ToDynamicResponse(errorResponse);
        }
    }

    [HttpGet("sales/excel")]
    public async Task<IActionResult> GetSalesExcelReport([FromQuery] DateTime date, CancellationToken cancellationToken = default)
    {
        try
        {
            var endDate = date.Date;
            var startDate = endDate.AddDays(-30);

            var reports = await _reportService.GetAllAsync(cancellationToken);
            var salesReport = reports.FirstOrDefault(r =>
                r.Type == ReportType.SalesReport &&
                r.DateRange.StartDate.Date == startDate.Date &&
                r.DateRange.EndDate.Date == endDate.Date);

            if (salesReport == null || string.IsNullOrEmpty(salesReport.ExcelFilePath))
            {
                var notFoundResponse = new ResponseType<object>
                {
                    StatusCode = 400,
                    Code = "REPORT_NOT_FOUND",
                    Errors = new Dictionary<string, string> { { "Date", "Excel sales report not found for the specified date" } }
                };
                return await this.ToDynamicResponse(notFoundResponse);
            }

            if (!System.IO.File.Exists(salesReport.ExcelFilePath))
            {
                var fileNotFoundResponse = new ResponseType<object>
                {
                    StatusCode = 400,
                    Code = "FILE_NOT_FOUND",
                    Errors = new Dictionary<string, string> { { "File", "Excel file not found on disk" } }
                };
                return await this.ToDynamicResponse(fileNotFoundResponse);
            }

            var fileContent = await _fileStorageService.RetrieveFileAsync(salesReport.ExcelFilePath, cancellationToken);

            Response.StatusCode = 203;
            return File(fileContent, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"sales-report-{startDate:yyyy-MM-dd}-to-{endDate:yyyy-MM-dd}.xlsx");
        }
        catch (Exception ex)
        {
            var errorResponse = new ResponseType<object>
            {
                StatusCode = 400,
                Code = "ERROR_RETRIEVING_REPORT",
                Errors = new Dictionary<string, string> { { "Error", ex.Message } }
            };
            return await this.ToDynamicResponse(errorResponse);
        }
    }
}