using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Handlers;

public class UpdateMessageSettingsCommandHandler : BaseHandler<UpdateMessageSettingsCommand, MessageSettingsResponse, UpdateMessageSettingsCommandHandler>
{
    private readonly IMessageSettingsService _messageSettingsService;

    public UpdateMessageSettingsCommandHandler(
        IServiceContext context,
        IMessageSettingsService messageSettingsService)
        : base(context)
    {
        _messageSettingsService = messageSettingsService;
    }

    public override async Task<MessageSettingsResponse> Handle(UpdateMessageSettingsCommand request, CancellationToken cancellationToken)
    {
        var settings = await _messageSettingsService.UpdateMessageSettingsAsync(
            request.UserId,
            request.AutoSave,
            request.BubbleColor,
            request.FontColor,
            cancellationToken
        );

        return new MessageSettingsResponse(
            settings.AutoSave,
            settings.BubbleColor,
            settings.FontColor
        );
    }
}
