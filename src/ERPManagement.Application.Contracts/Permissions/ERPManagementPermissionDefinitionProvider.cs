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
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ERPManagementResource>(name);
    }
}
