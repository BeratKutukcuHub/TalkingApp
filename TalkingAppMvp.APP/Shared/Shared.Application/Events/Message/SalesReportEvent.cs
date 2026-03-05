using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;

namespace TalkingAppMvp.App.Shared.Application.Events.Message;

public sealed record SalesReportEvent(
    Guid Id,
    Guid UserId,
    DateTime StartDate,
    DateTime EndDate,
    decimal TotalRevenue,
    List<PlanSalesData> SalesData,
    DateTime GeneratedAt
) : IEvent;

public sealed record PlanSalesData(
    string PlanName,
    int TotalSales,
    decimal Revenue,
    DateTime Date
);