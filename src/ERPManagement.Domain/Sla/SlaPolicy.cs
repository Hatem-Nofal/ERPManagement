using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace ERPManagement.Sla;
public class SlaPolicy : FullAuditedAggregateRoot<Guid>
{
    public string Name { get; private set; } = null!;
    public string Code { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public Guid? ProjectId { get; private set; }
    public Guid? WorkingCalendarId { get; private set; }
    protected SlaPolicy() { }
    public SlaPolicy(Guid id, string name, string code, string? description, bool isActive, Guid? projectId, Guid? workingCalendarId) : base(id)
    { Name = Check.NotNullOrWhiteSpace(name, nameof(name), SlaConsts.NameMaxLength).Trim(); Code = Check.NotNullOrWhiteSpace(code, nameof(code), SlaConsts.CodeMaxLength).Trim().ToUpperInvariant(); Description = Check.Length(description, nameof(description), SlaConsts.DescriptionMaxLength); IsActive = isActive; ProjectId = projectId; WorkingCalendarId = workingCalendarId; }
    public void SetActive(bool isActive) => IsActive = isActive;
}
