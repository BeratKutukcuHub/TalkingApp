using MediatR;
using TalkingAppMvp.APP.Identity.Application.DTOs;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;

public class GetUserMessagesQuery : IRequest<List<MessageDto>>
{
    public Guid UserId { get; set; }
}