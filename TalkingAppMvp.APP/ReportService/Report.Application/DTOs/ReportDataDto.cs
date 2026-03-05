using TalkingAppMvp.APP.Report.Domain.Enums;

namespace TalkingAppMvp.APP.Report.Application.DTOs;

public class ReportDataDto
{
    public string Title { get; set; } = string.Empty;
    public ReportType Type { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Dictionary<string, object> Data { get; set; } = new();
    public List<ChartDataDto> Charts { get; set; } = new();
}

public class ChartDataDto
{
    public string Title { get; set; } = string.Empty;
    public string ChartType { get; set; } = "Bar";
    public List<string> Labels { get; set; } = new();
    public List<decimal> Values { get; set; } = new();
}


