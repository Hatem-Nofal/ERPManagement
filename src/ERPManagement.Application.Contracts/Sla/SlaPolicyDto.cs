using System;
using Volo.Abp.Application.Dtos;
namespace ERPManagement.Sla;
public class SlaPolicyDto : FullAuditedEntityDto<Guid> { public string Name { get; set; } = null!; public string Code { get; set; } = null!; public string? Description { get; set; } public bool IsActive { get; set; } public Guid? ProjectId { get; set; } }
