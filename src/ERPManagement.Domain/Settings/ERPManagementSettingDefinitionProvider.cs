using Volo.Abp.Settings;

namespace ERPManagement.Settings;

public class ERPManagementSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(ERPManagementSettings.MySetting1));
    }
}
