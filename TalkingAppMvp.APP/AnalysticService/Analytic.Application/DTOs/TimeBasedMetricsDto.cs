namespace TalkingAppMvp.APP.Analytics.Application.DTOs;

public class TimeBasedMetricsDto
{
    public DateTime Date { get; set; }
    public int EventCount { get; set; }
    public decimal Revenue { get; set; }
    public Dictionary<string, int> EventCountsByType { get; set; } = new();
}
