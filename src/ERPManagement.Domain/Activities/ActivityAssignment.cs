using System;
using Volo.Abp.Domain.Entities;

namespace ERPManagement.Activities;

public class ActivityAssignment : Entity<Guid>
{
    public Guid ActivityId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid AssignedById { get; private set; }
    public DateTime AssignedAt { get; private set; }
    public ActivityAssignmentStatus Status { get; private set; }
    public int CompletionPercentage { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? Notes { get; private set; }
    protected ActivityAssignment() { }
    internal ActivityAssignment(Guid id, Guid activityId, Guid userId, Guid assignedById, DateTime assignedAt) : base(id)
    { ActivityId = activityId; UserId = userId; AssignedById = assignedById; AssignedAt = assignedAt; Status = ActivityAssignmentStatus.Assigned; }
    internal void ChangeStatus(ActivityAssignmentStatus status, DateTime now) { Status = status; if (status == ActivityAssignmentStatus.InProgress) StartedAt ??= now; if (status == ActivityAssignmentStatus.Completed) { CompletionPercentage = 100; CompletedAt = now; } }
}
