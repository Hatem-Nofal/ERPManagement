using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace ERPManagement.Activities;

public class ActivityComment : FullAuditedEntity<Guid>
{
    public Guid ActivityId { get; private set; }
    public string Text { get; private set; } = null!;
    protected ActivityComment() { }
    internal ActivityComment(Guid id, Guid activityId, string text) : base(id)
    { ActivityId = activityId; Text = Check.NotNullOrWhiteSpace(text, nameof(text), ActivityConsts.CommentMaxLength).Trim(); }
}
