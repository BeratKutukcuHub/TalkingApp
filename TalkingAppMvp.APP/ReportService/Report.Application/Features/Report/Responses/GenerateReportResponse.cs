namespace TalkingAppMvp.APP.Report.Application.Features.Report.Responses;

public class GenerateReportResponse
{
    public Guid ReportId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string DownloadUrl { get; set; } = string.Empty;
}




