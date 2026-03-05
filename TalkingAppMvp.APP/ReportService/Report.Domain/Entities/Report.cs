using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Report.Domain.Enums;
using TalkingAppMvp.APP.Report.Domain.ValueObjects;

namespace TalkingAppMvp.APP.Report.Domain.Entities;

public class Report : AggregateRoot
{
    public string Title { get; private set; }
    public ReportType Type { get; private set; }
    public ReportStatus Status { get; private set; }
    public DateRange DateRange { get; private set; }
    public FileMetadata? FileMetadata { get; private set; }
    public string? PdfFilePath { get; private set; }
    public string? ExcelFilePath { get; private set; }
    public Guid RequestedByUserId { get; private set; }
    public DateTime RequestedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? ErrorMessage { get; private set; }
    public string ParametersJson { get; private set; }

    private Report() { }

    public Report(
        string title,
        ReportType type,
        DateRange dateRange,
        Guid requestedByUserId,
        string parametersJson)
    {
        Title = title;
        Type = type;
        Status = ReportStatus.Pending;
        DateRange = dateRange;
        RequestedByUserId = requestedByUserId;
        RequestedAt = DateTime.UtcNow;
        ParametersJson = parametersJson;
    }

    public void MarkAsProcessing()
    {
        Status = ReportStatus.Processing;
    }

    public void MarkAsCompleted(FileMetadata fileMetadata)
    {
        Status = ReportStatus.Completed;
        FileMetadata = fileMetadata;
        CompletedAt = DateTime.UtcNow;
    }

    public void MarkAsCompletedWithFiles(string? pdfFilePath, string? excelFilePath)
    {
        Status = ReportStatus.Completed;
        PdfFilePath = pdfFilePath;
        ExcelFilePath = excelFilePath;
        CompletedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed(string errorMessage)
    {
        Status = ReportStatus.Failed;
        ErrorMessage = errorMessage;
        CompletedAt = DateTime.UtcNow;
    }
}
