using System;
using System.ComponentModel.DataAnnotations;
namespace ERPManagement.Sla;
public class CreateSlaPolicyDto { [Required, StringLength(SlaConsts.NameMaxLength)] public string Name { get; set; } = null!; [Required, StringLength(SlaConsts.CodeMaxLength)] public string Code { get; set; } = null!; [StringLength(SlaConsts.DescriptionMaxLength)] public string? Description { get; set; } public Guid? ProjectId { get; set; } public Guid? WorkingCalendarId { get; set; } }
