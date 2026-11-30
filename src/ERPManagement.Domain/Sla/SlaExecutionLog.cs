using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace ERPManagement.Sla;
public class SlaExecutionLog : CreationAuditedEntity<Guid>
{
    public Guid ActivityId { get; private set; }
    public Guid SlaPolicyId { get; private set; }
    public Guid SlaReminderRuleId { get; private set; }
    public DateTime ScheduledAt { get; private set; }
    public DateTime? TriggeredAt { get; private set; }
    public SlaExecutionStatus Status { get; private set; }
    public Guid? NotificationId { get; private set; }
    public string? ErrorMessage { get; private set; }
    protected SlaExecutionLog() { }
    internal SlaExecutionLog(Guid id, Guid activityId, Guid policyId, Guid ruleId, DateTime scheduledAt) : base(id)
    { ActivityId = activityId; SlaPolicyId = policyId; SlaReminderRuleId = ruleId; ScheduledAt = scheduledAt; Status = SlaExecutionStatus.Pending; }
    public void MarkDispatched(Guid notificationId, DateTime triggeredAt) { NotificationId = notificationId; TriggeredAt = triggeredAt; Status = SlaExecutionStatus.Dispatched; }
    public void MarkFailed(string errorMessage, DateTime triggeredAt) { ErrorMessage = errorMessage; TriggeredAt = triggeredAt; Status = SlaExecutionStatus.Failed; }
}
