namespace TalkingAppMvp.App.Shared.Domain;

public abstract class AggregateRoot
{
    public Guid Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime? UpdatedAt { get; protected set; }
    public Guid? CreatedBy { get; protected set; }
    public Guid? UpdatedBy { get; protected set; }
    public bool IsDeleted { get; protected set; }

    public void MarkAsDeleted()
    {
        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetAuditInfo(Guid? userId, bool isUpdate = false)
    {
        if (isUpdate)
        {
            UpdatedAt = DateTime.UtcNow;
            UpdatedBy = userId;
        }
        else
        {
            CreatedBy = userId;
        }
    }
}
