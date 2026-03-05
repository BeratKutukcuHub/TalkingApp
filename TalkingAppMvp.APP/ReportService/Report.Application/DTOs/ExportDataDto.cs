namespace TalkingAppMvp.APP.Report.Application.DTOs;

public class ExportDataDto
{
    public List<string> Headers { get; set; } = new();
    public List<List<object>> Rows { get; set; } = new();
    public string SheetName { get; set; } = "Sheet1";
}


