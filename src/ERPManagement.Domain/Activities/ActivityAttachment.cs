using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace ERPManagement.Activities;

public class ActivityAttachment : FullAuditedEntity<Guid>
{
    public Guid ActivityId { get; private set; }
    public string BlobName { get; private set; } = null!;
    public string FileName { get; private set; } = null!;
    public string? ContentType { get; private set; }
    public long Size { get; private set; }
    protected ActivityAttachment() { }
    internal ActivityAttachment(Guid id, Guid activityId, string blobName, string fileName, string? contentType, long size) : base(id)
    { ActivityId = activityId; BlobName = Check.NotNullOrWhiteSpace(blobName, nameof(blobName), 256); FileName = Check.NotNullOrWhiteSpace(fileName, nameof(fileName), 260); ContentType = Check.Length(contentType, nameof(contentType), 256); Size = size; }
}
