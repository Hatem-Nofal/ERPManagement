using System;
using Volo.Abp.Application.Dtos;

namespace ERPManagement.Projects;

public class GetProjectListInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public ProjectStatus? Status { get; set; }
    public Guid? ProjectManagerId { get; set; }
}
