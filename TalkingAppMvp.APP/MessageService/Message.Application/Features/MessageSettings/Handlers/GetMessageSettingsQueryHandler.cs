using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Handlers;

public class GetMessageSettingsQueryHandler : BaseHandler<GetMessageSettingsQuery, MessageSettingsResponse, GetMessageSettingsQueryHandler>
{
    private readonly IMessageSettingsService _messageSettingsService;

    public GetMessageSettingsQueryHandler(
        IServiceContext context,
        IMessageSettingsService messageSettingsService)
        : base(context)
    {
        _messageSettingsService = messageSettingsService;
    }

    public override async Task<MessageSettingsResponse> Handle(GetMessageSettingsQuery request, CancellationToken cancellationToken)
    {
        var settings = await _messageSettingsService.GetOrCreateUserSettingsAsync(request.UserId, cancellationToken);

        return new MessageSettingsResponse(
            settings.AutoSave,
            settings.BubbleColor,
            settings.FontColor
        );
    }
}
