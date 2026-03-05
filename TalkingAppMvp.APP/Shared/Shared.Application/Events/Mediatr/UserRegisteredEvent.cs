using MediatR;

namespace TalkingAppMvp.App.Shared.Application.Events.Mediatr;


public sealed record UserRegisteredEvent(
    Guid UserId,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    Guid PlanId
) : INotification;
