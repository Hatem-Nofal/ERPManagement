using System;
using System.ComponentModel.DataAnnotations;
using ERPManagement.Projects;
namespace ERPManagement.Activities;
public class CreateUpdateActivityDto
{
    [Required] public Guid ProjectId { get; set; }
    public Guid? ParentActivityId { get; set; }
    [Required, StringLength(ActivityConsts.CodeMaxLength)] public string Code { get; set; } = null!;
    [Required, StringLength(ActivityConsts.NameMaxLength)] public string Name { get; set; } = null!;
    [StringLength(ActivityConsts.DescriptionMaxLength)] public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    [Range(1, int.MaxValue)] public int Duration { get; set; }
    public ActivityDurationUnit DurationUnit { get; set; }
    public ProjectPriority Priority { get; set; }
    public Guid? SlaPolicyId { get; set; }
    public ActivityCompletionRule CompletionRule { get; set; } = ActivityCompletionRule.AllAssignees;
}
