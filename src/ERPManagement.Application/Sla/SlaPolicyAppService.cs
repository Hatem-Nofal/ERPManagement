using System;
using System.Linq;
using System.Threading.Tasks;
using ERPManagement.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
namespace ERPManagement.Sla;
[Authorize(ERPManagementPermissions.SlaPolicies.Default)]
public class SlaPolicyAppService : ERPManagementAppService, ISlaPolicyAppService
{
    private readonly IRepository<SlaPolicy, Guid> _policies;
    public SlaPolicyAppService(IRepository<SlaPolicy, Guid> policies) => _policies = policies;
    public async Task<SlaPolicyDto> GetAsync(Guid id) => Map(await _policies.GetAsync(id));
    public async Task<PagedResultDto<SlaPolicyDto>> GetListAsync(PagedAndSortedResultRequestDto input) { var q = await _policies.GetQueryableAsync(); var count = await AsyncExecuter.CountAsync(q); var items = await AsyncExecuter.ToListAsync(q.OrderBy(x => x.Name).Skip(input.SkipCount).Take(input.MaxResultCount)); return new(count, items.Select(Map).ToList()); }
    [Authorize(ERPManagementPermissions.SlaPolicies.Create)] public async Task<SlaPolicyDto> CreateAsync(CreateSlaPolicyDto input) { var normalized = input.Code.Trim().ToUpperInvariant(); var q = await _policies.GetQueryableAsync(); if (q.Any(x => x.Code == normalized)) throw new BusinessException(ERPManagementDomainErrorCodes.SlaPolicyCodeAlreadyExists); var policy = new SlaPolicy(GuidGenerator.Create(), input.Name, normalized, input.Description, true, input.ProjectId, input.WorkingCalendarId); await _policies.InsertAsync(policy, true); return Map(policy); }
    [Authorize(ERPManagementPermissions.SlaPolicies.Manage)] public async Task ActivateAsync(Guid id) { var p = await _policies.GetAsync(id); p.SetActive(true); await _policies.UpdateAsync(p, true); }
    [Authorize(ERPManagementPermissions.SlaPolicies.Manage)] public async Task DeactivateAsync(Guid id) { var p = await _policies.GetAsync(id); p.SetActive(false); await _policies.UpdateAsync(p, true); }
    [Authorize(ERPManagementPermissions.SlaPolicies.Delete)] public Task DeleteAsync(Guid id) => _policies.DeleteAsync(id, true);
    private static SlaPolicyDto Map(SlaPolicy p) => new() { Id = p.Id, Name = p.Name, Code = p.Code, Description = p.Description, IsActive = p.IsActive, ProjectId = p.ProjectId, CreationTime = p.CreationTime, CreatorId = p.CreatorId, LastModificationTime = p.LastModificationTime, LastModifierId = p.LastModifierId };
}
