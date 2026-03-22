using MediatR;
using TalkingAppMvp.APP.Message.Domain.Entities;

namespace TalkingAppMvp.APP.Message.Application.Features.Settings.Queries_Commands;

public record UpdateMessageSettingsCommand(
    bool AutoSave,
    string BubbleColor,
    string FontColor,
    bool RequireApproval
) : IRequest<TalkingAppMvp.APP.Message.Domain.Entities.MessageSettings>;