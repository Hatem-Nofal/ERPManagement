using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace ERPManagement.Projects;

public interface IProjectAppService : IApplicationService
{
    Task<ProjectDto> GetAsync(Guid id);
    Task<PagedResultDto<ProjectDto>> GetListAsync(GetProjectListInput input);
    Task<ProjectDto> CreateAsync(CreateUpdateProjectDto input);
    Task<ProjectDto> UpdateAsync(Guid id, CreateUpdateProjectDto input);
    Task DeleteAsync(Guid id);
    Task AddMemberAsync(Guid id, Guid userId);
    Task RemoveMemberAsync(Guid id, Guid userId);
}
