using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Subscriber.Domain.ValueObjects;

namespace TalkingAppMvp.APP.Subscriber.Domain.Entities;

public class Plan : AggregateRoot
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public int DurationInDays { get; private set; }
    public PlanLimits Limits { get; private set; }
    public bool IsActive { get; private set; }
    public ICollection<Subscription> Subscriptions { get; private set; } = new List<Subscription>();

    private Plan() { }

    public Plan(string name, string description, decimal price, int durationInDays, PlanLimits limits)
    {
        Name = name;
        Description = description;
        Price = price;
        DurationInDays = durationInDays;
        Limits = limits;
        IsActive = true;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void UpdatePrice(decimal price)
    {
        Price = price;
    }

    public void UpdateDescription(string description)
    {
        Description = description;
    }

    public void UpdateLimits(PlanLimits limits)
    {
        Limits = limits;
    }

    public void UpdateDetails(string name, string description, decimal price, int durationInDays, PlanLimits limits)
    {
        Name = name;
        Description = description;
        Price = price;
        DurationInDays = durationInDays;
        Limits = limits;
    }

    public bool IsUnlimited() => DurationInDays == 0;
}
