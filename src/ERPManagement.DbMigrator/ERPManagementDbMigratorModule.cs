using ERPManagement.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace ERPManagement.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(ERPManagementEntityFrameworkCoreModule),
    typeof(ERPManagementApplicationContractsModule)
)]
public class ERPManagementDbMigratorModule : AbpModule
{
}
