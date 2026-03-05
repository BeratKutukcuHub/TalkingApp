using MediatR;

namespace TalkingAppMvp.App.Shared.Application.Events.Mediatr;

public sealed record OrderCompletedEvent(
    Guid OrderId,
    Guid UserId,
    decimal TotalAmount,
    string Currency,
    string CustomerName,
    string CustomerEmail
) : INotification;
