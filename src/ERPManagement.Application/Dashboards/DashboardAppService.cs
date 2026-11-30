using System;
using System.Linq;
using System.Threading.Tasks;
using ERPManagement.Activities;
using ERPManagement.Permissions;
using ERPManagement.Projects;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Domain.Repositories;
namespace ERPManagement.Dashboards;
[Authorize(ERPManagementPermissions.Projects.Default)] public class DashboardAppService : ERPManagementAppService
{
    private readonly IRepository<Project, Guid> _projects; private readonly IRepository<ProjectActivity, Guid> _activities;
    public DashboardAppService(IRepository<Project, Guid> projects, IRepository<ProjectActivity, Guid> activities) { _projects = projects; _activities = activities; }
    public async Task<ManagementDashboardDto> GetManagementAsync() { var projects = await _projects.GetQueryableAsync(); var activities = await _activities.GetQueryableAsync(); var now = Clock.Now; return new() { TotalProjects = await AsyncExecuter.CountAsync(projects), ActiveProjects = await AsyncExecuter.CountAsync(projects.Where(x => x.Status == ProjectStatus.InProgress)), CompletedProjects = await AsyncExecuter.CountAsync(projects.Where(x => x.Status == ProjectStatus.Completed)), TotalActivities = await AsyncExecuter.CountAsync(activities), CompletedActivities = await AsyncExecuter.CountAsync(activities.Where(x => x.Status == ActivityStatus.Completed)), OverdueActivities = await AsyncExecuter.CountAsync(activities.Where(x => x.DueDate < now && x.Status != ActivityStatus.Completed && x.Status != ActivityStatus.Cancelled)) }; }
}
