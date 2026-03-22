namespace TalkingAppMvp.App.Shared.Application.Interfaces
{
    public interface ICurrentUser
    {
        Guid Id { get; }
        bool IsAuthenticated { get; }
        string Email { get; }
        string Username { get; }
        string PhoneNumber { get; }
        Guid PlanId { get; }
        List<string> Roles { get; }
        Guid CorrelationId { get; }
        string IpAddress { get; }
        string UserAgent { get; }
    }
}