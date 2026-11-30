using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace ERPManagement.Projects;

public class Project : FullAuditedAggregateRoot<Guid>
{
    public const int CodeMaxLength = 32;
    public const int NameMaxLength = 256;
    public const int DescriptionMaxLength = 4000;
    public const int NotesMaxLength = 4000;
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime PlannedEndDate { get; private set; }
    public DateTime? ActualEndDate { get; private set; }
    public Guid ProjectManagerId { get; private set; }
    public Guid? DepartmentId { get; private set; }
    public ProjectPriority Priority { get; private set; }
    public ProjectStatus Status { get; private set; }
    public Guid? SlaPolicyId { get; private set; }
    public string? Notes { get; private set; }
    protected Project() { }
    internal Project(Guid id, string code, string name, DateTime startDate, DateTime plannedEndDate, Guid projectManagerId, ProjectPriority priority, ProjectStatus status) : base(id)
    { SetCode(code); SetName(name); SetSchedule(startDate, plannedEndDate); ProjectManagerId = projectManagerId; Priority = priority; Status = status; }
    internal void Update(string code, string name, string? description, DateTime startDate, DateTime plannedEndDate, Guid projectManagerId, Guid? departmentId, ProjectPriority priority, string? notes)
    { SetCode(code); SetName(name); Description = Check.Length(description, nameof(description), DescriptionMaxLength); SetSchedule(startDate, plannedEndDate); ProjectManagerId = projectManagerId; DepartmentId = departmentId; Priority = priority; Notes = Check.Length(notes, nameof(notes), NotesMaxLength); }
    internal void ChangeStatus(ProjectStatus status, DateTime? actualEndDate = null) { Status = status; ActualEndDate = status == ProjectStatus.Completed ? actualEndDate ?? DateTime.UtcNow : null; }
    private void SetCode(string code) => Code = Check.NotNullOrWhiteSpace(code, nameof(code), CodeMaxLength).Trim().ToUpperInvariant();
    private void SetName(string name) => Name = Check.NotNullOrWhiteSpace(name, nameof(name), NameMaxLength).Trim();
    private void SetSchedule(DateTime startDate, DateTime plannedEndDate) { if (plannedEndDate.Date < startDate.Date) throw new BusinessException(ERPManagementDomainErrorCodes.ProjectPlannedEndDateBeforeStartDate); StartDate = startDate.Date; PlannedEndDate = plannedEndDate.Date; }
}
