using TalkingAppMvp.APP.Message.Application.Features.Settings.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Settings.Handlers;

public class UpdateMessageSettingsCommandHandler : BaseHandler<UpdateMessageSettingsCommand, TalkingAppMvp.APP.Message.Domain.Entities.MessageSettings, UpdateMessageSettingsCommandHandler>
{
    private readonly IMessageSettingsService _messageSettingsService;

    public UpdateMessageSettingsCommandHandler(IServiceContext context, IMessageSettingsService messageSettingsService)
        : base(context)
    {
        _messageSettingsService = messageSettingsService;
    }

    public override async Task<TalkingAppMvp.APP.Message.Domain.Entities.MessageSettings> Handle(UpdateMessageSettingsCommand request, CancellationToken cancellationToken)
    {
        return await _messageSettingsService.UpdateMessageSettingsAsync(
            Context.CurrentUser.Id,
            request.AutoSave,
            request.BubbleColor,
            request.FontColor,
            cancellationToken);
    }
}