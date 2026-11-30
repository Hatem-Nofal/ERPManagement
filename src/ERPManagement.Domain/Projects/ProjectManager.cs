using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;
namespace ERPManagement.Projects;
public class ProjectManager : DomainService
{
    private readonly IRepository<Project, Guid> _projects;
    private readonly IRepository<ProjectMember, Guid> _members;
    public ProjectManager(IRepository<Project, Guid> projects, IRepository<ProjectMember, Guid> members) { _projects = projects; _members = members; }
    public async Task<Project> CreateAsync(Guid id, string code, string name, DateTime startDate, DateTime plannedEndDate, Guid managerId, ProjectPriority priority, ProjectStatus status, CancellationToken cancellationToken = default)
    { await EnsureCodeIsUniqueAsync(code, null); return new Project(id, code, name, startDate, plannedEndDate, managerId, priority, status); }
    public async Task UpdateAsync(Project project, string code, string name, string? description, DateTime startDate, DateTime plannedEndDate, Guid managerId, Guid? departmentId, ProjectPriority priority, string? notes)
    { await EnsureCodeIsUniqueAsync(code, project.Id); project.Update(code, name, description, startDate, plannedEndDate, managerId, departmentId, priority, notes); }
    public async Task<ProjectMember> AddMemberAsync(Guid projectId, Guid userId)
    { var query = await _members.GetQueryableAsync(); if (query.Any(x => x.ProjectId == projectId && x.UserId == userId)) throw new BusinessException(ERPManagementDomainErrorCodes.ProjectMemberAlreadyExists); return new ProjectMember(GuidGenerator.Create(), projectId, userId, Clock.Now); }
    private async Task EnsureCodeIsUniqueAsync(string code, Guid? excludedId)
    { var normalized = Check.NotNullOrWhiteSpace(code, nameof(code), Project.CodeMaxLength).Trim().ToUpperInvariant(); var query = await _projects.GetQueryableAsync(); if (query.Any(x => x.Code == normalized && (!excludedId.HasValue || x.Id != excludedId.Value))) throw new BusinessException(ERPManagementDomainErrorCodes.ProjectCodeAlreadyExists).WithData("code", normalized); }
}
