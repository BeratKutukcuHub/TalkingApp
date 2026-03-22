using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Subscriber.Domain.Entities;

public class Subscription : AggregateRoot
{
    public Guid UserId { get; private set; }
    public Guid PlanId { get; private set; }
    public Plan Plan { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public bool IsActive { get; private set; }
    public bool AutoRenew { get; private set; }
    public int CurrentRoomCount { get; private set; }
    public int CurrentMessageUsage { get; private set; }
    public int CurrentRoomCreatedUsage { get; private set; }
    public int CurrentJoinToRoomUsage { get; private set; }
    public int CurrentAIUsage { get; private set; }

    private Subscription() { }

    public Subscription(Guid userId, Guid planId, DateTime startDate, DateTime? endDate, bool autoRenew = false)
    {
        UserId = userId;
        PlanId = planId;
        StartDate = startDate;
        EndDate = endDate;
        IsActive = true;
        AutoRenew = autoRenew;
        CurrentRoomCount = 0;
        CurrentMessageUsage = 0;
        CurrentRoomCreatedUsage = 0;
        CurrentJoinToRoomUsage = 0;
        CurrentAIUsage = 0;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void EnableAutoRenew()
    {
        AutoRenew = true;
    }

    public void DisableAutoRenew()
    {
        AutoRenew = false;
    }

    public void ExtendSubscription(int days)
    {
        if (EndDate.HasValue)
        {
            EndDate = EndDate.Value.AddDays(days);
        }
        else
        {
            EndDate = DateTime.UtcNow.AddDays(days);
        }
    }

    public bool IsExpired()
    {
        if (!EndDate.HasValue) return false;
        return DateTime.UtcNow >= EndDate.Value;
    }

    public void ChangePlan(Guid newPlanId, DateTime? newEndDate)
    {
        PlanId = newPlanId;
        EndDate = newEndDate;
    }

    public void IncrementRoomCount()
    {
        CurrentRoomCount++;
    }

    public void DecrementRoomCount()
    {
        if (CurrentRoomCount > 0)
            CurrentRoomCount--;
    }

    public void IncrementMessageUsage()
    {
        CurrentMessageUsage++;
    }

    public void IncrementRoomCreatedUsage()
    {
        CurrentRoomCreatedUsage++;
    }

    public void IncrementJoinToRoomUsage()
    {
        CurrentJoinToRoomUsage++;
    }

    public void ResetAllUsage()
    {
        CurrentMessageUsage = 0;
        CurrentRoomCreatedUsage = 0;
        CurrentJoinToRoomUsage = 0;
        CurrentAIUsage = 0;
    }

    public bool CanCreateRoom(int maxRooms)
    {
        if (maxRooms == -1) return true; // Unlimited
        return CurrentRoomCreatedUsage < maxRooms;
    }

    public bool CanSendMessage(int maxDailyMessages)
    {
        if (maxDailyMessages == -1) return true; // Unlimited
        return CurrentMessageUsage < maxDailyMessages;
    }

    public bool CanJoinRoom(int maxRoomJoins)
    {
        if (maxRoomJoins == -1) return true; // Unlimited
        return CurrentJoinToRoomUsage < maxRoomJoins;
    }

    public bool CanSendAIMessage(int maxAIMessages)
    {
        if (maxAIMessages == -1) return true; // Unlimited
        if (CurrentAIUsage < maxAIMessages)
        {
            CurrentAIUsage++;
            return true;
        }
        return false;
    }
}
