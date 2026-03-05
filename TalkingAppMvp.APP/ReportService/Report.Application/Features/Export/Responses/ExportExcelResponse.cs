namespace TalkingAppMvp.APP.Report.Application.Features.Export.Responses;

public class ExportExcelResponse
{
    public Guid ExportJobId { get; set; }
    public string DownloadUrl { get; set; } = string.Empty;
    public int TotalRecords { get; set; }
}




