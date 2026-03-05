namespace TalkingAppMvp.APP.Analytics.Application.Features.Dashboard.Responses;

public class DashboardOverviewResponse
{
    public List<KpiItem> Kpis { get; set; } = new();
    public List<TrendItem> MessageTrend { get; set; } = new();
    public List<TrendItem> ActiveTrend { get; set; } = new();
}

public class KpiItem
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public int Value { get; set; }
    public double DeltaPct { get; set; }
}

public class TrendItem
{
    public string Day { get; set; } = string.Empty;
    public string Month { get; set; } = string.Empty;
    public int Value { get; set; }
}
