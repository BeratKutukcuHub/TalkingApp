namespace TalkingAppMvp.APP.Subscriber.Domain.ValueObjects;

public class PlanLimits
{
    public int MaxRooms { get; private set; }
    public int MaxRoomParticipants { get; private set; }
    public int MaxDailyMessages { get; private set; }
    public int MaxAIMessages { get; private set; }
    public bool CanApplyRoomRestrictions { get; private set; }
    public bool CanCustomizeRoomAppearance { get; private set; }
    public bool CanToggleRoomVisibility { get; private set; }

    private PlanLimits() { }

    public PlanLimits(
        int maxRooms,
        int maxRoomParticipants,
        int maxDailyMessages,
        int maxAIMessages,
        bool canApplyRoomRestrictions,
        bool canCustomizeRoomAppearance,
        bool canToggleRoomVisibility)
    {
        MaxRooms = maxRooms;
        MaxRoomParticipants = maxRoomParticipants;
        MaxDailyMessages = maxDailyMessages;
        MaxAIMessages = maxAIMessages;
        CanApplyRoomRestrictions = canApplyRoomRestrictions;
        CanCustomizeRoomAppearance = canCustomizeRoomAppearance;
        CanToggleRoomVisibility = canToggleRoomVisibility;
    }

    public bool IsUnlimitedRooms() => MaxRooms == -1;
    public bool IsUnlimitedMessages() => MaxDailyMessages == -1;
    public bool IsUnlimitedAI() => MaxAIMessages == -1;
}
