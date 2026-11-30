using System;
using System.Linq;
using System.Threading.Tasks;
using ERPManagement.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;

namespace ERPManagement.Projects;

[Authorize(ERPManagementPermissions.Projects.Default)]
public class ProjectAppService : ERPManagementAppService, IProjectAppService
{
    private readonly IRepository<Project, Guid> _projects;
    private readonly IRepository<ProjectMember, Guid> _members;
    private readonly ProjectManager _projectManager;
    public ProjectAppService(IRepository<Project, Guid> projects, IRepository<ProjectMember, Guid> members, ProjectManager projectManager)
    { _projects = projects; _members = members; _projectManager = projectManager; }
    public async Task<ProjectDto> GetAsync(Guid id) => Map(await _projects.GetAsync(id));
    public async Task<PagedResultDto<ProjectDto>> GetListAsync(GetProjectListInput input)
    {
        var query = await _projects.GetQueryableAsync();
        if (!string.IsNullOrWhiteSpace(input.Filter)) query = query.Where(x => x.Code.Contains(input.Filter!) || x.Name.Contains(input.Filter!));
        if (input.Status.HasValue) query = query.Where(x => x.Status == input.Status.Value);
        if (input.ProjectManagerId.HasValue) query = query.Where(x => x.ProjectManagerId == input.ProjectManagerId.Value);
        var total = await AsyncExecuter.CountAsync(query);
        var projects = await AsyncExecuter.ToListAsync(query.OrderBy(x => x.PlannedEndDate).Skip(input.SkipCount).Take(input.MaxResultCount));
        return new PagedResultDto<ProjectDto>(total, projects.Select(Map).ToList());
    }
    [Authorize(ERPManagementPermissions.Projects.Create)]
    public async Task<ProjectDto> CreateAsync(CreateUpdateProjectDto input)
    {
        var project = await _projectManager.CreateAsync(GuidGenerator.Create(), input.Code, input.Name, input.StartDate, input.PlannedEndDate, input.ProjectManagerId, input.Priority, ProjectStatus.Draft);
        await _projectManager.UpdateAsync(project, input.Code, input.Name, input.Description, input.StartDate, input.PlannedEndDate, input.ProjectManagerId, input.DepartmentId, input.Priority, input.Notes);
        await _projects.InsertAsync(project, autoSave: true);
        return Map(project);
    }
    [Authorize(ERPManagementPermissions.Projects.Edit)]
    public async Task<ProjectDto> UpdateAsync(Guid id, CreateUpdateProjectDto input)
    {
        var project = await _projects.GetAsync(id);
        await _projectManager.UpdateAsync(project, input.Code, input.Name, input.Description, input.StartDate, input.PlannedEndDate, input.ProjectManagerId, input.DepartmentId, input.Priority, input.Notes);
        await _projects.UpdateAsync(project, autoSave: true);
        return Map(project);
    }
    [Authorize(ERPManagementPermissions.Projects.Delete)]
    public Task DeleteAsync(Guid id) => _projects.DeleteAsync(id, autoSave: true);
    [Authorize(ERPManagementPermissions.Projects.ManageMembers)]
    public async Task AddMemberAsync(Guid id, Guid userId) { await _projects.GetAsync(id); await _members.InsertAsync(await _projectManager.AddMemberAsync(id, userId), autoSave: true); }
    [Authorize(ERPManagementPermissions.Projects.ManageMembers)]
    public async Task RemoveMemberAsync(Guid id, Guid userId) { var query = await _members.GetQueryableAsync(); var member = await AsyncExecuter.FirstOrDefaultAsync(query.Where(x => x.ProjectId == id && x.UserId == userId)); if (member != null) await _members.DeleteAsync(member, autoSave: true); }
    private static ProjectDto Map(Project x) => new() { Id = x.Id, Code = x.Code, Name = x.Name, Description = x.Description, StartDate = x.StartDate, PlannedEndDate = x.PlannedEndDate, ActualEndDate = x.ActualEndDate, ProjectManagerId = x.ProjectManagerId, DepartmentId = x.DepartmentId, Priority = x.Priority, Status = x.Status, SlaPolicyId = x.SlaPolicyId, Notes = x.Notes, CreationTime = x.CreationTime, CreatorId = x.CreatorId, LastModificationTime = x.LastModificationTime, LastModifierId = x.LastModifierId };
}
