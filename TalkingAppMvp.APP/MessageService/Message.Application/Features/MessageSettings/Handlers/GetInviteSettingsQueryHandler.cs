using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Handlers;

public class GetInviteSettingsQueryHandler : BaseHandler<GetInviteSettingsQuery, InviteSettingsResponse, GetInviteSettingsQueryHandler>
{
    private readonly IMessageSettingsService _messageSettingsService;

    public GetInviteSettingsQueryHandler(
        IServiceContext context,
        IMessageSettingsService messageSettingsService)
        : base(context)
    {
        _messageSettingsService = messageSettingsService;
    }

    public override async Task<InviteSettingsResponse> Handle(GetInviteSettingsQuery request, CancellationToken cancellationToken)
    {
        var settings = await _messageSettingsService.GetOrCreateUserSettingsAsync(request.UserId, cancellationToken);

        return new InviteSettingsResponse(settings.RequireApproval);
    }
}
