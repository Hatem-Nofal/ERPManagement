using System;
using Volo.Abp.Domain.Entities;
namespace ERPManagement.Projects;
public class ProjectMember : Entity<Guid>
{
    public Guid ProjectId { get; private set; }
    public Guid UserId { get; private set; }
    public DateTime AddedAt { get; private set; }
    protected ProjectMember() { }
    internal ProjectMember(Guid id, Guid projectId, Guid userId, DateTime addedAt) : base(id) { ProjectId = projectId; UserId = userId; AddedAt = addedAt; }
}
