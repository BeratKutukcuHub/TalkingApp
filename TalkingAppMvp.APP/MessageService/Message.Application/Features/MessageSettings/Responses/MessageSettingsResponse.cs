namespace TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Responses;

public record MessageSettingsResponse(
    bool AutoSave,
    string BubbleColor,
    string FontColor
);
