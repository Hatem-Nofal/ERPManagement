using ERPManagement.Projects;
using ERPManagement.Activities;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace ERPManagement.EntityFrameworkCore;

public static class ERPManagementDbContextModelCreatingExtensions
{
    public static void ConfigureProjectManagement(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<Project>(b =>
        {
            b.ToTable(ERPManagementConsts.DbTablePrefix + "Projects", ERPManagementConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Code).IsRequired().HasMaxLength(Project.CodeMaxLength);
            b.Property(x => x.Name).IsRequired().HasMaxLength(Project.NameMaxLength);
            b.Property(x => x.Description).HasMaxLength(Project.DescriptionMaxLength);
            b.Property(x => x.Notes).HasMaxLength(Project.NotesMaxLength);
            b.HasIndex(x => x.Code).IsUnique();
            b.HasIndex(x => new { x.Status, x.PlannedEndDate });
            b.HasIndex(x => x.ProjectManagerId);
            b.HasMany<ProjectMember>().WithOne().HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ProjectMember>(b =>
        {
            b.ToTable(ERPManagementConsts.DbTablePrefix + "ProjectMembers", ERPManagementConsts.DbSchema);
            b.ConfigureByConvention();
            b.HasIndex(x => new { x.ProjectId, x.UserId }).IsUnique();
            b.HasIndex(x => x.UserId);
        });
    }
}

public static class ActivityManagementDbContextModelCreatingExtensions
{
    public static void ConfigureActivityManagement(this ModelBuilder builder)
    {
        builder.Entity<ProjectActivity>(b =>
        {
            b.ToTable(ERPManagementConsts.DbTablePrefix + "Activities", ERPManagementConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Code).IsRequired().HasMaxLength(ActivityConsts.CodeMaxLength);
            b.Property(x => x.Name).IsRequired().HasMaxLength(ActivityConsts.NameMaxLength);
            b.Property(x => x.Description).HasMaxLength(ActivityConsts.DescriptionMaxLength);
            b.HasIndex(x => x.Code).IsUnique();
            b.HasIndex(x => new { x.ProjectId, x.Status, x.DueDate });
            b.HasIndex(x => x.ParentActivityId);
        });
        builder.Entity<ActivityAssignment>(b =>
        {
            b.ToTable(ERPManagementConsts.DbTablePrefix + "ActivityAssignments", ERPManagementConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Notes).HasMaxLength(ActivityConsts.CommentMaxLength);
            b.HasIndex(x => new { x.ActivityId, x.UserId }).IsUnique();
            b.HasIndex(x => new { x.UserId, x.Status });
            b.HasOne<ProjectActivity>().WithMany().HasForeignKey(x => x.ActivityId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<ActivityComment>(b =>
        {
            b.ToTable(ERPManagementConsts.DbTablePrefix + "ActivityComments", ERPManagementConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Text).IsRequired().HasMaxLength(ActivityConsts.CommentMaxLength);
            b.HasIndex(x => new { x.ActivityId, x.CreationTime });
            b.HasOne<ProjectActivity>().WithMany().HasForeignKey(x => x.ActivityId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<ActivityHistory>(b =>
        {
            b.ToTable(ERPManagementConsts.DbTablePrefix + "ActivityHistories", ERPManagementConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.OldValue).HasMaxLength(ActivityConsts.HistoryValueMaxLength);
            b.Property(x => x.NewValue).HasMaxLength(ActivityConsts.HistoryValueMaxLength);
            b.HasIndex(x => new { x.ActivityId, x.PerformedAt });
            b.HasOne<ProjectActivity>().WithMany().HasForeignKey(x => x.ActivityId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<ActivityAttachment>(b =>
        {
            b.ToTable(ERPManagementConsts.DbTablePrefix + "ActivityAttachments", ERPManagementConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.BlobName).IsRequired().HasMaxLength(256);
            b.Property(x => x.FileName).IsRequired().HasMaxLength(260);
            b.Property(x => x.ContentType).HasMaxLength(256);
            b.HasIndex(x => x.ActivityId);
            b.HasOne<ProjectActivity>().WithMany().HasForeignKey(x => x.ActivityId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
