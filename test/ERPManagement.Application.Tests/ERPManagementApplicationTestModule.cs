using Volo.Abp.Modularity;

namespace ERPManagement;

[DependsOn(
    typeof(ERPManagementApplicationModule),
    typeof(ERPManagementDomainTestModule)
)]
public class ERPManagementApplicationTestModule : AbpModule
{

}
