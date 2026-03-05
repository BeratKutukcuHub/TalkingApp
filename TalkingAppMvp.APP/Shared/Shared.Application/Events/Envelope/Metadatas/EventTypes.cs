namespace TalkingAppMvp.App.Shared.Domain.Constants;

public static class EventTypes
{
    public const string UserRegistered = "UserRegistered";
    public const string OrderCompleted = "OrderCompleted";
    public const string SentMessage = "SentMessage";
    public const string SentMessageToGroup = "SentMessageToGroup";
    public const string AISuggested = "AISuggested";
    public const string AIProposalRejected = "AIProposalRejected";
    public const string AIProposalAccepted = "AIProposalAccepted";
    public const string PlanPurchased = "PlanPurchased";
    public const string UserJoinedToRoom = "UserJoinedToRoom";
    public const string UserLogin = "UserLogin";
    public const string PlanDetailUpdate = "PlanDetailUpdate";
    public const string OrderCreated = "OrderCreated";
    public const string OrderSuccess = "OrderSuccess";
    public const string OrderFailure = "OrderFailure";
    public const string PlanExpired = "PlanExpired";
    public const string PlanRepurchased = "PlanRepurchased";
    public const string NotificationRequested = "NotificationRequested";
}
