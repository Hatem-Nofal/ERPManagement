using ERPManagement.Projects;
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
