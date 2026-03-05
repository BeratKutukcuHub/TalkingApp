namespace TalkingAppMvp.APP.Report.Infrastructure.Configuration;

public class FileStorageSettings
{
    public string BasePath { get; set; } = string.Empty;
    public string ExcelFolder { get; set; } = "Excel";
    public string PdfFolder { get; set; } = "Pdf";
    public long MaxFileSizeBytes { get; set; } = 10485760;
}
