using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
namespace ERPManagement.Activities;
public interface IActivityAppService : IApplicationService
{
    Task<ActivityDto> GetAsync(Guid id);
    Task<PagedResultDto<ActivityDto>> GetListAsync(GetActivityListInput input);
    Task<ActivityDto> CreateAsync(CreateUpdateActivityDto input);
    Task<ActivityDto> UpdateAsync(Guid id, CreateUpdateActivityDto input);
    Task DeleteAsync(Guid id);
    Task AssignAsync(Guid id, Guid userId);
    Task UpdateProgressAsync(Guid id, int progressPercentage);
    Task CompleteAsync(Guid id);
}
