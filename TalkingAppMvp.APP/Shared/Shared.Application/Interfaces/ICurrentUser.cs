namespace TalkingAppMvp.App.Shared.Application.Interfaces
{
    public interface ICurrentUser
    {
        Guid Id { get; }
        bool IsAuthenticated { get; }
        string Email { get; }
        string Role { get; }
        Guid CorrelationId { get; }
        string IpAddress { get; }
        string UserAgent { get; }
        Guid PlanId { get; }
    }
}