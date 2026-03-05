using OfficeOpenXml;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Report.Application.DTOs;
using TalkingAppMvp.APP.Report.Application.Interfaces;
using TalkingAppMvp.APP.Report.Domain.Exceptions;
using TalkingAppMvp.App.Shared.Application.Events.Message;

namespace TalkingAppMvp.APP.Report.Infrastructure.Services;

public class ExcelService : IExcelService
{
    private readonly ILogSerilog<ExcelService> _logger;

    public ExcelService(ILogSerilog<ExcelService> logger)
    {
        _logger = logger;
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public async Task<byte[]> GenerateExcelAsync(ExportDataDto data, CancellationToken cancellationToken = default)
    {
        try
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add(data.SheetName);

            if (data.Headers != null && data.Headers.Any())
            {
                for (int i = 0; i < data.Headers.Count; i++)
                {
                    worksheet.Cells[1, i + 1].Value = data.Headers[i];
                    worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                }
            }

            if (data.Rows != null && data.Rows.Any())
            {
                for (int row = 0; row < data.Rows.Count; row++)
                {
                    var rowData = data.Rows[row];
                    for (int col = 0; col < rowData.Count; col++)
                    {
                        worksheet.Cells[row + 2, col + 1].Value = rowData[col];
                    }
                }
            }

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            var logSource = new LogSource(nameof(ExcelService), nameof(GenerateExcelAsync));
            return await package.GetAsByteArrayAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(ExcelService), nameof(GenerateExcelAsync));
            _logger.Error("Failed to generate Excel file", ex, logSource);
            throw new FileStorageException(nameof(ExcelService), nameof(GenerateExcelAsync), "Excel generation failed");
        }
    }

    public async Task<byte[]> GenerateMultiSheetExcelAsync(
        Dictionary<string, ExportDataDto> sheets,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var package = new ExcelPackage();

            foreach (var sheet in sheets)
            {
                var worksheet = package.Workbook.Worksheets.Add(sheet.Key);
                var data = sheet.Value;

                if (data.Headers != null && data.Headers.Any())
                {
                    for (int i = 0; i < data.Headers.Count; i++)
                    {
                        worksheet.Cells[1, i + 1].Value = data.Headers[i];
                        worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                    }
                }

                if (data.Rows != null && data.Rows.Any())
                {
                    for (int row = 0; row < data.Rows.Count; row++)
                    {
                        var rowData = data.Rows[row];
                        for (int col = 0; col < rowData.Count; col++)
                        {
                            worksheet.Cells[row + 2, col + 1].Value = rowData[col];
                        }
                    }
                }

                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            }

            var logSource = new LogSource(nameof(ExcelService), nameof(GenerateMultiSheetExcelAsync));
            return await package.GetAsByteArrayAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(ExcelService), nameof(GenerateMultiSheetExcelAsync));
            _logger.Error("Failed to generate multi-sheet Excel file", ex, logSource);
            throw new FileStorageException(nameof(ExcelService), nameof(GenerateMultiSheetExcelAsync), "Multi-sheet Excel generation failed");
        }
    }

    public async Task<byte[]> GenerateSalesReportAsync(SalesReportEvent salesData, CancellationToken cancellationToken = default)
    {
        try
        {
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Sales Report");

            var headers = new[] { "Plan Name", "Total Sales", "Revenue", "Date" };
            for (int i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
                worksheet.Cells[1, i + 1].Style.Font.Bold = true;
            }

            for (int row = 0; row < salesData.SalesData.Count; row++)
            {
                var data = salesData.SalesData[row];
                worksheet.Cells[row + 2, 1].Value = data.PlanName;
                worksheet.Cells[row + 2, 2].Value = data.TotalSales;
                worksheet.Cells[row + 2, 3].Value = data.Revenue;
                worksheet.Cells[row + 2, 4].Value = data.Date.ToString("yyyy-MM-dd");
            }

            var summaryRow = salesData.SalesData.Count + 4;
            worksheet.Cells[summaryRow, 1].Value = "Total Revenue:";
            worksheet.Cells[summaryRow, 1].Style.Font.Bold = true;
            worksheet.Cells[summaryRow, 2].Value = salesData.TotalRevenue;
            worksheet.Cells[summaryRow, 2].Style.Font.Bold = true;

            worksheet.Cells[summaryRow + 1, 1].Value = "Report Period:";
            worksheet.Cells[summaryRow + 1, 1].Style.Font.Bold = true;
            worksheet.Cells[summaryRow + 1, 2].Value = $"{salesData.StartDate:yyyy-MM-dd} - {salesData.EndDate:yyyy-MM-dd}";

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            var logSource = new LogSource(nameof(ExcelService), nameof(GenerateSalesReportAsync));
            return await package.GetAsByteArrayAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(ExcelService), nameof(GenerateSalesReportAsync));
            _logger.Error("Failed to generate sales report Excel", ex, logSource);
            throw new FileStorageException(nameof(ExcelService), nameof(GenerateSalesReportAsync), "Sales report Excel generation failed");
        }
    }
}
