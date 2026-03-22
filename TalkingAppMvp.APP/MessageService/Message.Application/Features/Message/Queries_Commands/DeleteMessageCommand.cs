using MediatR;

namespace TalkingAppMvp.APP.Message.Application.Features.Message.Queries_Commands;

public class DeleteMessageCommand : IRequest<Unit>
{
    public Guid MessageId { get; set; }
}