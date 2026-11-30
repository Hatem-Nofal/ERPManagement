using System;
using System.Linq;
using System.Threading.Tasks;
using ERPManagement.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace ERPManagement.Activities;

[Authorize(ERPManagementPermissions.Activities.Default)]
public class ActivityAppService : ERPManagementAppService, IActivityAppService
{
    private readonly IRepository<ProjectActivity, Guid> _activities;
    private readonly IRepository<ActivityAssignment, Guid> _assignments;
    private readonly ProjectActivityManager _manager;
    public ActivityAppService(IRepository<ProjectActivity, Guid> activities, IRepository<ActivityAssignment, Guid> assignments, ProjectActivityManager manager)
    { _activities = activities; _assignments = assignments; _manager = manager; }
    public async Task<ActivityDto> GetAsync(Guid id) => Map(await _activities.GetAsync(id));
    public async Task<PagedResultDto<ActivityDto>> GetListAsync(GetActivityListInput input)
    {
        var query = await _activities.GetQueryableAsync();
        if (input.ProjectId.HasValue) query = query.Where(x => x.ProjectId == input.ProjectId.Value);
        if (input.Status.HasValue) query = query.Where(x => x.Status == input.Status.Value);
        if (!string.IsNullOrWhiteSpace(input.Filter)) query = query.Where(x => x.Code.Contains(input.Filter!) || x.Name.Contains(input.Filter!));
        if (input.AssignedUserId.HasValue) { var assignments = await _assignments.GetQueryableAsync(); var ids = assignments.Where(x => x.UserId == input.AssignedUserId.Value).Select(x => x.ActivityId); query = query.Where(x => ids.Contains(x.Id)); }
        var total = await AsyncExecuter.CountAsync(query);
        var activities = await AsyncExecuter.ToListAsync(query.OrderBy(x => x.DueDate).Skip(input.SkipCount).Take(input.MaxResultCount));
        return new PagedResultDto<ActivityDto>(total, activities.Select(Map).ToList());
    }
    [Authorize(ERPManagementPermissions.Activities.Create)]
    public async Task<ActivityDto> CreateAsync(CreateUpdateActivityDto input)
    {
        var activity = await _manager.CreateAsync(GuidGenerator.Create(), input.ProjectId, input.Code, input.Name, input.StartDate, input.Duration, input.DurationUnit, input.Priority, input.ParentActivityId, input.SlaPolicyId, input.CompletionRule);
        await _manager.UpdateAsync(activity, input.Code, input.Name, input.Description, input.StartDate, input.Duration, input.DurationUnit, input.Priority, input.ParentActivityId, input.SlaPolicyId, input.CompletionRule);
        await _activities.InsertAsync(activity, autoSave: true);
        return Map(activity);
    }
    [Authorize(ERPManagementPermissions.Activities.Edit)]
    public async Task<ActivityDto> UpdateAsync(Guid id, CreateUpdateActivityDto input)
    {
        var activity = await _activities.GetAsync(id);
        if (activity.ProjectId != input.ProjectId) throw new BusinessException("ERPManagement:ActivityProjectCannotChange");
        await _manager.UpdateAsync(activity, input.Code, input.Name, input.Description, input.StartDate, input.Duration, input.DurationUnit, input.Priority, input.ParentActivityId, input.SlaPolicyId, input.CompletionRule);
        await _activities.UpdateAsync(activity, autoSave: true);
        return Map(activity);
    }
    [Authorize(ERPManagementPermissions.Activities.Delete)]
    public Task DeleteAsync(Guid id) => _activities.DeleteAsync(id, autoSave: true);
    [Authorize(ERPManagementPermissions.Activities.Assign)]
    public async Task AssignAsync(Guid id, Guid userId)
    { var activity = await _activities.GetAsync(id); var assignment = await _manager.AssignAsync(activity, userId, CurrentUser.GetId()); await _assignments.InsertAsync(assignment); await _activities.UpdateAsync(activity, autoSave: true); }
    [Authorize(ERPManagementPermissions.Activities.UpdateProgress)]
    public async Task UpdateProgressAsync(Guid id, int progressPercentage)
    { var activity = await _activities.GetAsync(id); _manager.UpdateProgress(activity, progressPercentage); await _activities.UpdateAsync(activity, autoSave: true); }
    [Authorize(ERPManagementPermissions.Activities.Complete)]
    public async Task CompleteAsync(Guid id)
    { var activity = await _activities.GetAsync(id); await _manager.CompleteAsync(activity, CurrentUser.GetId()); await _activities.UpdateAsync(activity, autoSave: true); }
    private static ActivityDto Map(ProjectActivity x) => new() { Id = x.Id, ProjectId = x.ProjectId, ParentActivityId = x.ParentActivityId, Code = x.Code, Name = x.Name, Description = x.Description, StartDate = x.StartDate, Duration = x.Duration, DurationUnit = x.DurationUnit, DueDate = x.DueDate, Priority = x.Priority, Status = x.Status, ProgressPercentage = x.ProgressPercentage, SlaPolicyId = x.SlaPolicyId, CompletionRule = x.CompletionRule, CreationTime = x.CreationTime, CreatorId = x.CreatorId, LastModificationTime = x.LastModificationTime, LastModifierId = x.LastModifierId };
}
