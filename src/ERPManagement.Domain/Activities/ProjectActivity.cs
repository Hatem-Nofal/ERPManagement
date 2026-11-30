using System;
using ERPManagement.Projects;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace ERPManagement.Activities;

public class ProjectActivity : FullAuditedAggregateRoot<Guid>
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public Guid ProjectId { get; private set; }
    public Guid? ParentActivityId { get; private set; }
    public DateTime StartDate { get; private set; }
    public int Duration { get; private set; }
    public ActivityDurationUnit DurationUnit { get; private set; }
    public DateTime DueDate { get; private set; }
    public ProjectPriority Priority { get; private set; }
    public ActivityStatus Status { get; private set; }
    public int ProgressPercentage { get; private set; }
    public Guid? SlaPolicyId { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public Guid? CompletedById { get; private set; }
    public ActivityCompletionRule CompletionRule { get; private set; }

    protected ProjectActivity() { }

    internal ProjectActivity(Guid id, Guid projectId, string code, string name, DateTime startDate, int duration,
        ActivityDurationUnit durationUnit, ProjectPriority priority, Guid? parentActivityId, Guid? slaPolicyId,
        ActivityCompletionRule completionRule) : base(id)
    {
        ProjectId = projectId;
        SetCode(code);
        SetName(name);
        SetSchedule(startDate, duration, durationUnit);
        Priority = priority;
        ParentActivityId = parentActivityId;
        SlaPolicyId = slaPolicyId;
        CompletionRule = completionRule;
        Status = ActivityStatus.Pending;
    }

    internal void Update(string code, string name, string? description, DateTime startDate, int duration,
        ActivityDurationUnit durationUnit, ProjectPriority priority, Guid? parentActivityId, Guid? slaPolicyId,
        ActivityCompletionRule completionRule)
    {
        SetCode(code);
        SetName(name);
        Description = Check.Length(description, nameof(description), ActivityConsts.DescriptionMaxLength);
        SetSchedule(startDate, duration, durationUnit);
        Priority = priority;
        ParentActivityId = parentActivityId;
        SlaPolicyId = slaPolicyId;
        CompletionRule = completionRule;
    }

    internal void UpdateProgress(int percentage)
    {
        if (percentage is < 0 or > 100) throw new BusinessException(ERPManagementDomainErrorCodes.ActivityInvalidProgress);
        ProgressPercentage = percentage;
        if (percentage > 0 && Status is (ActivityStatus.Pending or ActivityStatus.Assigned)) Status = ActivityStatus.InProgress;
    }

    internal void ChangeStatus(ActivityStatus status) => Status = status;

    internal void Complete(Guid userId, DateTime completedAt)
    {
        Status = ActivityStatus.Completed;
        ProgressPercentage = 100;
        CompletedById = userId;
        CompletedAt = completedAt;
    }

    private void SetCode(string code) => Code = Check.NotNullOrWhiteSpace(code, nameof(code), ActivityConsts.CodeMaxLength).Trim().ToUpperInvariant();
    private void SetName(string name) => Name = Check.NotNullOrWhiteSpace(name, nameof(name), ActivityConsts.NameMaxLength).Trim();
    private void SetSchedule(DateTime startDate, int duration, ActivityDurationUnit unit)
    {
        if (duration <= 0) throw new BusinessException(ERPManagementDomainErrorCodes.ActivityInvalidDuration);
        StartDate = startDate;
        Duration = duration;
        DurationUnit = unit;
        DueDate = CalculateDueDate(startDate, duration, unit);
    }

    public static DateTime CalculateDueDate(DateTime startDate, int duration, ActivityDurationUnit unit)
    {
        return unit switch
        {
            ActivityDurationUnit.Hours => startDate.AddHours(duration),
            ActivityDurationUnit.Days => startDate.AddDays(duration),
            ActivityDurationUnit.WorkingDays => AddWorkingDays(startDate, duration),
            _ => throw new BusinessException(ERPManagementDomainErrorCodes.ActivityInvalidDuration)
        };
    }

    private static DateTime AddWorkingDays(DateTime startDate, int duration)
    {
        var result = startDate;
        var remainingDays = duration;
        while (remainingDays > 0)
        {
            result = result.AddDays(1);
            if (result.DayOfWeek is not DayOfWeek.Friday and not DayOfWeek.Saturday) remainingDays--;
        }
        return result;
    }
}
