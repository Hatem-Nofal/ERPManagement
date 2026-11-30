using System;
using Volo.Abp.Domain.Entities;

namespace ERPManagement.Activities;

public class ActivityHistory : Entity<Guid>
{
    public Guid ActivityId { get; private set; }
    public ActivityHistoryAction Action { get; private set; }
    public string? OldValue { get; private set; }
    public string? NewValue { get; private set; }
    public Guid? PerformedById { get; private set; }
    public DateTime PerformedAt { get; private set; }
    protected ActivityHistory() { }
    internal ActivityHistory(Guid id, Guid activityId, ActivityHistoryAction action, string? oldValue, string? newValue, Guid? performedById, DateTime performedAt) : base(id)
    { ActivityId = activityId; Action = action; OldValue = oldValue; NewValue = newValue; PerformedById = performedById; PerformedAt = performedAt; }
}
