namespace TalkingAppMvp.APP.TalkingApp.API.RequestDtos.Message;

public record UpdateMessageSettingsRequest(
    bool AutoSave,
    string BubbleColor,
    string FontColor,
    bool RequireApproval);