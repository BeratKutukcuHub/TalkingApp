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
    public int DailyMessageCount { get; private set; }
    public DateTime LastMessageResetDate { get; private set; }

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
        DailyMessageCount = 0;
        LastMessageResetDate = DateTime.UtcNow.Date;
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

    public void IncrementMessageCount()
    {
        ResetDailyMessageCountIfNeeded();
        DailyMessageCount++;
    }

    public void ResetDailyMessageCountIfNeeded()
    {
        var today = DateTime.UtcNow.Date;
        if (LastMessageResetDate < today)
        {
            DailyMessageCount = 0;
            LastMessageResetDate = today;
        }
    }

    public bool CanCreateRoom(int maxRooms)
    {
        if (maxRooms == -1) return true; // Unlimited
        return CurrentRoomCount < maxRooms;
    }

    public bool CanSendMessage(int maxDailyMessages)
    {
        ResetDailyMessageCountIfNeeded();
        if (maxDailyMessages == -1) return true; // Unlimited
        return DailyMessageCount < maxDailyMessages;
    }
}
