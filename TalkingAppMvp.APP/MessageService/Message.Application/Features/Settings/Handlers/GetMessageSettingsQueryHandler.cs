using TalkingAppMvp.APP.Message.Application.Features.Settings.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Settings.Handlers;

public class GetMessageSettingsQueryHandler : BaseHandler<GetMessageSettingsQuery, TalkingAppMvp.APP.Message.Domain.Entities.MessageSettings, GetMessageSettingsQueryHandler>
{
    private readonly IMessageSettingsService _messageSettingsService;

    public GetMessageSettingsQueryHandler(IServiceContext context, IMessageSettingsService messageSettingsService)
        : base(context)
    {
        _messageSettingsService = messageSettingsService;
    }

    public override async Task<TalkingAppMvp.APP.Message.Domain.Entities.MessageSettings> Handle(GetMessageSettingsQuery request, CancellationToken cancellationToken)
    {
        return await _messageSettingsService.GetOrCreateUserSettingsAsync(Context.CurrentUser.Id, cancellationToken);
    }
}