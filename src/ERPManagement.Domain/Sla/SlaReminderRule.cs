using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace ERPManagement.Sla;
public class SlaReminderRule : Entity<Guid>
{
    public Guid SlaPolicyId { get; private set; }
    public string Name { get; private set; } = null!;
    public SlaTriggerType TriggerType { get; private set; }
    public int TriggerValue { get; private set; }
    public SlaTriggerUnit TriggerUnit { get; private set; }
    public SlaRecipientType RecipientType { get; private set; }
    public Guid? EmailTemplateId { get; private set; }
    public bool IsActive { get; private set; }
    public int ExecutionOrder { get; private set; }
    public int EscalationLevel { get; private set; }
    protected SlaReminderRule() { }
    internal SlaReminderRule(Guid id, Guid policyId, string name, SlaTriggerType triggerType, int triggerValue, SlaTriggerUnit triggerUnit, SlaRecipientType recipientType, Guid? emailTemplateId, bool isActive, int executionOrder, int escalationLevel) : base(id)
    { if (triggerValue < 0) throw new BusinessException(ERPManagementDomainErrorCodes.SlaTriggerValueInvalid); SlaPolicyId = policyId; Name = Check.NotNullOrWhiteSpace(name, nameof(name), SlaConsts.NameMaxLength); TriggerType = triggerType; TriggerValue = triggerValue; TriggerUnit = triggerUnit; RecipientType = recipientType; EmailTemplateId = emailTemplateId; IsActive = isActive; ExecutionOrder = executionOrder; EscalationLevel = escalationLevel; }
}
