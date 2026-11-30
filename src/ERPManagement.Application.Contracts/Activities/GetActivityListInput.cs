using System;
using Volo.Abp.Application.Dtos;
namespace ERPManagement.Activities;
public class GetActivityListInput : PagedAndSortedResultRequestDto
{
    public Guid? ProjectId { get; set; }
    public Guid? AssignedUserId { get; set; }
    public ActivityStatus? Status { get; set; }
    public string? Filter { get; set; }
}
