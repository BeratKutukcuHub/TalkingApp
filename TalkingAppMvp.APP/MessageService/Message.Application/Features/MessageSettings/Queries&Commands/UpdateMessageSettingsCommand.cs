using MediatR;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Responses;

namespace TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Queries_Commands;

public record UpdateMessageSettingsCommand(
    Guid UserId,
    bool AutoSave,
    string BubbleColor,
    string FontColor
) : IRequest<MessageSettingsResponse>;
