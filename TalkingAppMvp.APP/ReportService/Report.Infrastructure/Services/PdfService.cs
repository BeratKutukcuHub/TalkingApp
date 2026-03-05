using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Report.Application.DTOs;
using TalkingAppMvp.APP.Report.Application.Interfaces;
using TalkingAppMvp.APP.Report.Domain.Exceptions;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Report.Infrastructure.Services;

public class PdfService : IPdfService
{
    private readonly ILogSerilog<PdfService> _logger;

    public PdfService(ILogSerilog<PdfService> logger)
    {
        _logger = logger;
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<byte[]> GenerateReportPdfAsync(
        ReportDataDto data,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Text(data.Title)
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(20);

                            column.Item().Text($"Report Period: {data.StartDate:yyyy-MM-dd} to {data.EndDate:yyyy-MM-dd}")
                                .FontSize(14).SemiBold();

                            if (data.Data.Any())
                            {
                                column.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Element(CellStyle).Text("Property");
                                        header.Cell().Element(CellStyle).Text("Value");
                                    });

                                    foreach (var item in data.Data)
                                    {
                                        table.Cell().Element(CellStyle).Text(item.Key);
                                        table.Cell().Element(CellStyle).Text(item.Value?.ToString() ?? "");
                                    }
                                });
                            }

                            if (data.Charts.Any())
                            {
                                column.Item().Text("Charts Data").FontSize(16).SemiBold();
                                
                                foreach (var chart in data.Charts)
                                {
                                    column.Item().Table(table =>
                                    {
                                        table.ColumnsDefinition(columns =>
                                        {
                                            columns.RelativeColumn();
                                            columns.RelativeColumn();
                                        });

                                        table.Header(header =>
                                        {
                                            header.Cell().Element(CellStyle).Text($"{chart.Title} - Labels");
                                            header.Cell().Element(CellStyle).Text("Values");
                                        });

                                        for (int i = 0; i < chart.Labels.Count && i < chart.Values.Count; i++)
                                        {
                                            table.Cell().Element(CellStyle).Text(chart.Labels[i]);
                                            table.Cell().Element(CellStyle).Text(chart.Values[i].ToString("F2"));
                                        }
                                    });
                                }
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Generated on ");
                            x.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC")).SemiBold();
                        });
                });
            });

            var logSource = new LogSource(nameof(PdfService), nameof(GenerateReportPdfAsync));
            return await Task.FromResult(document.GeneratePdf());
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(PdfService), nameof(GenerateReportPdfAsync));
            _logger.Error("Failed to generate report PDF for {Title}", ex, logSource, data.Title);
            throw new FileStorageException(nameof(PdfService), nameof(GenerateReportPdfAsync), "PDF generation failed");
        }
    }

    public async Task<byte[]> GenerateSalesReportAsync(
        SalesReportEvent salesData,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header()
                        .Text($"Sales Report ({salesData.StartDate:yyyy-MM-dd} to {salesData.EndDate:yyyy-MM-dd})")
                        .SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(column =>
                        {
                            column.Spacing(20);

                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Text("Plan Name");
                                    header.Cell().Element(CellStyle).Text("Total Sales");
                                    header.Cell().Element(CellStyle).Text("Revenue");
                                    header.Cell().Element(CellStyle).Text("Date");
                                });

                                foreach (var item in salesData.SalesData)
                                {
                                    table.Cell().Element(CellStyle).Text(item.PlanName);
                                    table.Cell().Element(CellStyle).Text(item.TotalSales.ToString());
                                    table.Cell().Element(CellStyle).Text($"${item.Revenue:F2}");
                                    table.Cell().Element(CellStyle).Text(item.Date.ToString("yyyy-MM-dd"));
                                }
                            });

                            column.Item().Row(row =>
                            {
                                row.RelativeItem().Text("");
                                row.ConstantItem(200).Text($"Total Revenue: ${salesData.TotalRevenue:F2}")
                                    .SemiBold().FontSize(14).AlignRight();
                            });
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Generated on ");
                            x.Span(salesData.GeneratedAt.ToString("yyyy-MM-dd HH:mm:ss UTC")).SemiBold();
                        });
                });
            });

            var logSource = new LogSource(nameof(PdfService), nameof(GenerateSalesReportAsync));
            return await Task.FromResult(document.GeneratePdf());
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(PdfService), nameof(GenerateSalesReportAsync));
            _logger.Error("Failed to generate sales report PDF for period {StartDate} - {EndDate}", ex, logSource, salesData.StartDate, salesData.EndDate);
            throw new FileStorageException(nameof(PdfService), nameof(GenerateSalesReportAsync), "PDF generation failed");
        }
    }

    private static IContainer CellStyle(IContainer container)
    {
        return container.DefaultTextStyle(x => x.FontSize(9)).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
    }
}