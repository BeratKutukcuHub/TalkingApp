using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Handlers;

public class UpdateInviteSettingsCommandHandler : BaseHandler<UpdateInviteSettingsCommand, InviteSettingsResponse, UpdateInviteSettingsCommandHandler>
{
    private readonly IMessageSettingsService _messageSettingsService;

    public UpdateInviteSettingsCommandHandler(
        IServiceContext context,
        IMessageSettingsService messageSettingsService)
        : base(context)
    {
        _messageSettingsService = messageSettingsService;
    }

    public override async Task<InviteSettingsResponse> Handle(UpdateInviteSettingsCommand request, CancellationToken cancellationToken)
    {
        var settings = await _messageSettingsService.UpdateInviteSettingsAsync(
            request.UserId,
            request.RequireApproval,
            cancellationToken
        );

        return new InviteSettingsResponse(settings.RequireApproval);
    }
}
