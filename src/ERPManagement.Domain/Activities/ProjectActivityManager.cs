using System;
using System.Linq;
using System.Threading.Tasks;
using ERPManagement.Projects;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace ERPManagement.Activities;

public class ProjectActivityManager : DomainService
{
    private readonly IRepository<ProjectActivity, Guid> _activities;
    private readonly IRepository<ActivityAssignment, Guid> _assignments;
    private readonly IRepository<Project, Guid> _projects;
    public ProjectActivityManager(IRepository<ProjectActivity, Guid> activities, IRepository<ActivityAssignment, Guid> assignments, IRepository<Project, Guid> projects)
    { _activities = activities; _assignments = assignments; _projects = projects; }
    public async Task<ProjectActivity> CreateAsync(Guid id, Guid projectId, string code, string name, DateTime startDate, int duration, ActivityDurationUnit unit, ProjectPriority priority, Guid? parentActivityId, Guid? slaPolicyId, ActivityCompletionRule completionRule)
    {
        var project = await _projects.GetAsync(projectId);
        if (project.Status is ProjectStatus.Completed or ProjectStatus.Cancelled) throw new BusinessException(ERPManagementDomainErrorCodes.ActivityProjectIsClosed);
        await EnsureCodeIsUniqueAsync(code, null);
        return new ProjectActivity(id, projectId, code, name, startDate, duration, unit, priority, parentActivityId, slaPolicyId, completionRule);
    }
    public async Task UpdateAsync(ProjectActivity activity, string code, string name, string? description, DateTime startDate, int duration, ActivityDurationUnit unit, ProjectPriority priority, Guid? parentActivityId, Guid? slaPolicyId, ActivityCompletionRule completionRule)
    { await EnsureCodeIsUniqueAsync(code, activity.Id); activity.Update(code, name, description, startDate, duration, unit, priority, parentActivityId, slaPolicyId, completionRule); }
    public async Task<ActivityAssignment> AssignAsync(ProjectActivity activity, Guid userId, Guid assignedById)
    { var query = await _assignments.GetQueryableAsync(); if (query.Any(x => x.ActivityId == activity.Id && x.UserId == userId)) throw new BusinessException(ERPManagementDomainErrorCodes.ActivityAssignmentAlreadyExists); activity.ChangeStatus(ActivityStatus.Assigned); return new ActivityAssignment(GuidGenerator.Create(), activity.Id, userId, assignedById, Clock.Now); }
    public async Task<bool> CanCompleteAsync(ProjectActivity activity)
    { var query = await _assignments.GetQueryableAsync(); var assignments = query.Where(x => x.ActivityId == activity.Id).ToList(); if (assignments.Count == 0) return false; return activity.CompletionRule == ActivityCompletionRule.AllAssignees ? assignments.All(x => x.Status == ActivityAssignmentStatus.Completed) : assignments.Any(x => x.Status == ActivityAssignmentStatus.Completed); }
    public void UpdateProgress(ProjectActivity activity, int progressPercentage) => activity.UpdateProgress(progressPercentage);
    public async Task CompleteAsync(ProjectActivity activity, Guid userId)
    { if (!await CanCompleteAsync(activity)) throw new BusinessException(ERPManagementDomainErrorCodes.ActivityCannotBeCompleted); activity.Complete(userId, Clock.Now); }
    private async Task EnsureCodeIsUniqueAsync(string code, Guid? excludedId)
    { var normalized = Check.NotNullOrWhiteSpace(code, nameof(code), ActivityConsts.CodeMaxLength).Trim().ToUpperInvariant(); var query = await _activities.GetQueryableAsync(); if (query.Any(x => x.Code == normalized && (!excludedId.HasValue || x.Id != excludedId.Value))) throw new BusinessException(ERPManagementDomainErrorCodes.ActivityCodeAlreadyExists).WithData("code", normalized); }
}
