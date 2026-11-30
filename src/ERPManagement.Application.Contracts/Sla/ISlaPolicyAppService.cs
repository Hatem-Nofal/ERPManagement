using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
namespace ERPManagement.Sla;
public interface ISlaPolicyAppService : IApplicationService { Task<SlaPolicyDto> GetAsync(Guid id); Task<PagedResultDto<SlaPolicyDto>> GetListAsync(PagedAndSortedResultRequestDto input); Task<SlaPolicyDto> CreateAsync(CreateSlaPolicyDto input); Task ActivateAsync(Guid id); Task DeactivateAsync(Guid id); Task DeleteAsync(Guid id); }
