namespace TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Responses;

public record UpdateSubscriberUsageResponse(
    bool Success,
    int? RemainingLimit,
    string? ErrorMessage
);
