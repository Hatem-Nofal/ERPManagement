using Volo.Abp.Modularity;

namespace ERPManagement;

[DependsOn(
    typeof(ERPManagementDomainModule),
    typeof(ERPManagementTestBaseModule)
)]
public class ERPManagementDomainTestModule : AbpModule
{

}
