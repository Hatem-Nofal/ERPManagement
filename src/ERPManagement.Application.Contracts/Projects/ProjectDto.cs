using System;
using Volo.Abp.Application.Dtos;

namespace ERPManagement.Projects;

public class ProjectDto : FullAuditedEntityDto<Guid>
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime PlannedEndDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    public Guid ProjectManagerId { get; set; }
    public Guid? DepartmentId { get; set; }
    public ProjectPriority Priority { get; set; }
    public ProjectStatus Status { get; set; }
    public Guid? SlaPolicyId { get; set; }
    public string? Notes { get; set; }
}
