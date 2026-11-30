using ERPManagement.Sla;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace ERPManagement.EntityFrameworkCore;
public static class SlaManagementDbContextModelCreatingExtensions
{
    public static void ConfigureSlaManagement(this ModelBuilder builder)
    {
        builder.Entity<SlaPolicy>(b => { b.ToTable(ERPManagementConsts.DbTablePrefix + "SlaPolicies", ERPManagementConsts.DbSchema); b.ConfigureByConvention(); b.Property(x => x.Code).IsRequired().HasMaxLength(SlaConsts.CodeMaxLength); b.Property(x => x.Name).IsRequired().HasMaxLength(SlaConsts.NameMaxLength); b.Property(x => x.Description).HasMaxLength(SlaConsts.DescriptionMaxLength); b.HasIndex(x => x.Code).IsUnique(); b.HasIndex(x => new { x.ProjectId, x.IsActive }); });
        builder.Entity<SlaReminderRule>(b => { b.ToTable(ERPManagementConsts.DbTablePrefix + "SlaReminderRules", ERPManagementConsts.DbSchema); b.ConfigureByConvention(); b.Property(x => x.Name).IsRequired().HasMaxLength(SlaConsts.NameMaxLength); b.HasIndex(x => new { x.SlaPolicyId, x.ExecutionOrder }); b.HasOne<SlaPolicy>().WithMany().HasForeignKey(x => x.SlaPolicyId).OnDelete(DeleteBehavior.Cascade); });
        builder.Entity<SlaExecutionLog>(b => { b.ToTable(ERPManagementConsts.DbTablePrefix + "SlaExecutionLogs", ERPManagementConsts.DbSchema); b.ConfigureByConvention(); b.Property(x => x.ErrorMessage).HasMaxLength(SlaConsts.DescriptionMaxLength); b.HasIndex(x => new { x.ActivityId, x.SlaReminderRuleId, x.ScheduledAt }).IsUnique(); b.HasIndex(x => new { x.Status, x.ScheduledAt }); });
    }
}
