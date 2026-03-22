using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Message.Application.Features.Message.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Message.Handlers;

public class DeleteMessageCommandHandler : BaseHandler<DeleteMessageCommand, Unit, DeleteMessageCommandHandler>
{
    private readonly IChatMessageService _chatMessageService;

    public DeleteMessageCommandHandler(
        IServiceContext context,
        IChatMessageService chatMessageService)
        : base(context)
    {
        _chatMessageService = chatMessageService;
    }

    public override async Task<Unit> Handle(DeleteMessageCommand request, CancellationToken ct)
    {
        await _chatMessageService.DeleteAsync(request.MessageId, ct);
        await Context.UnitOfWork.SaveChangesAsync(ct);
        
        return Unit.Value;
    }
}