using ERPManagement.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace ERPManagement.Permissions;

public class ERPManagementPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(ERPManagementPermissions.GroupName);

        var projects = myGroup.AddPermission(ERPManagementPermissions.Projects.Default, L("Permission:Projects"));
        projects.AddChild(ERPManagementPermissions.Projects.Create, L("Permission:Projects.Create"));
        projects.AddChild(ERPManagementPermissions.Projects.Edit, L("Permission:Projects.Edit"));
        projects.AddChild(ERPManagementPermissions.Projects.Delete, L("Permission:Projects.Delete"));
        projects.AddChild(ERPManagementPermissions.Projects.ManageMembers, L("Permission:Projects.ManageMembers"));
        projects.AddChild(ERPManagementPermissions.Projects.Complete, L("Permission:Projects.Complete"));
        projects.AddChild(ERPManagementPermissions.Projects.Reopen, L("Permission:Projects.Reopen"));
        var activities = myGroup.AddPermission(ERPManagementPermissions.Activities.Default, L("Permission:Activities"));
        activities.AddChild(ERPManagementPermissions.Activities.Create, L("Permission:Activities.Create"));
        activities.AddChild(ERPManagementPermissions.Activities.Edit, L("Permission:Activities.Edit"));
        activities.AddChild(ERPManagementPermissions.Activities.Delete, L("Permission:Activities.Delete"));
        activities.AddChild(ERPManagementPermissions.Activities.Assign, L("Permission:Activities.Assign"));
        activities.AddChild(ERPManagementPermissions.Activities.UpdateProgress, L("Permission:Activities.UpdateProgress"));
        activities.AddChild(ERPManagementPermissions.Activities.Complete, L("Permission:Activities.Complete"));
        activities.AddChild(ERPManagementPermissions.Activities.ViewAll, L("Permission:Activities.ViewAll"));
        var sla = myGroup.AddPermission(ERPManagementPermissions.SlaPolicies.Default, L("Permission:SlaPolicies"));
        sla.AddChild(ERPManagementPermissions.SlaPolicies.Create, L("Permission:SlaPolicies.Create"));
        sla.AddChild(ERPManagementPermissions.SlaPolicies.Edit, L("Permission:SlaPolicies.Edit"));
        sla.AddChild(ERPManagementPermissions.SlaPolicies.Delete, L("Permission:SlaPolicies.Delete"));
        sla.AddChild(ERPManagementPermissions.SlaPolicies.Manage, L("Permission:SlaPolicies.Manage"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ERPManagementResource>(name);
    }
}
