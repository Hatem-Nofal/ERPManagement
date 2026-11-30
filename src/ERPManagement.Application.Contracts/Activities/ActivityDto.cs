using System;
using ERPManagement.Projects;
using Volo.Abp.Application.Dtos;
namespace ERPManagement.Activities;
public class ActivityDto : FullAuditedEntityDto<Guid>
{
    public Guid ProjectId { get; set; }
    public Guid? ParentActivityId { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public int Duration { get; set; }
    public ActivityDurationUnit DurationUnit { get; set; }
    public DateTime DueDate { get; set; }
    public ProjectPriority Priority { get; set; }
    public ActivityStatus Status { get; set; }
    public int ProgressPercentage { get; set; }
    public Guid? SlaPolicyId { get; set; }
    public ActivityCompletionRule CompletionRule { get; set; }
}
