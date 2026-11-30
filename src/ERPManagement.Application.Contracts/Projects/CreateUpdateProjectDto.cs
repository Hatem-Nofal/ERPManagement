using System;
using System.ComponentModel.DataAnnotations;
using ERPManagement.Projects;

namespace ERPManagement.Projects;

public class CreateUpdateProjectDto
{
    [Required, StringLength(ProjectConsts.CodeMaxLength)] public string Code { get; set; } = null!;
    [Required, StringLength(ProjectConsts.NameMaxLength)] public string Name { get; set; } = null!;
    [StringLength(ProjectConsts.DescriptionMaxLength)] public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime PlannedEndDate { get; set; }
    [Required] public Guid ProjectManagerId { get; set; }
    public Guid? DepartmentId { get; set; }
    public ProjectPriority Priority { get; set; }
    [StringLength(ProjectConsts.NotesMaxLength)] public string? Notes { get; set; }
}
