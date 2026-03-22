using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Message.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace TalkingAppMvp.APP.Message.Domain.Entities;

public class MessageSettings : AggregateRoot
{
    public Guid UserId { get; private set; }
    public bool AutoSave { get; private set; }
    public string BubbleColor { get; private set; } = "#FF9B51";
    public string FontColor { get; private set; } = "#25343F";
    public bool RequireApproval { get; private set; }

    private MessageSettings() { }

    private MessageSettings(Guid userId, bool autoSave, string bubbleColor, string fontColor, bool requireApproval)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        AutoSave = autoSave;
        BubbleColor = bubbleColor;
        FontColor = fontColor;
        RequireApproval = requireApproval;
    }

    public static MessageSettings Create(Guid userId, bool autoSave = true, string bubbleColor = "#FF9B51", string fontColor = "#25343F", bool requireApproval = true)
    {
        ValidateColorFormat(bubbleColor, nameof(bubbleColor));
        ValidateColorFormat(fontColor, nameof(fontColor));
        
        return new MessageSettings(userId, autoSave, bubbleColor, fontColor, requireApproval);
    }

    public void UpdateMessageSettings(bool autoSave, string bubbleColor, string fontColor)
    {
        ValidateColorFormat(bubbleColor, nameof(bubbleColor));
        ValidateColorFormat(fontColor, nameof(fontColor));
        
        AutoSave = autoSave;
        BubbleColor = bubbleColor;
        FontColor = fontColor;
    }

    public void UpdateInviteSettings(bool requireApproval)
    {
        RequireApproval = requireApproval;
    }

    private static void ValidateColorFormat(string color, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(color))
        {
            throw new MessageSettingsValidationException($"{parameterName} cannot be null or empty", nameof(MessageSettings), nameof(ValidateColorFormat));
        }

        var hexColorPattern = @"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$";
        if (!Regex.IsMatch(color, hexColorPattern))
        {
            throw new MessageSettingsValidationException($"{parameterName} must be a valid hex color format (e.g., #FF9B51 or #FFF)", nameof(MessageSettings), nameof(ValidateColorFormat));
        }
    }
}
