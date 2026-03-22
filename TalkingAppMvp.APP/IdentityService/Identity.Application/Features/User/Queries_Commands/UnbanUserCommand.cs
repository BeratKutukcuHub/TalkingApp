using MediatR;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;

public class UnbanUserCommand : IRequest<Unit>
{
    public Guid UserId { get; set; }
}