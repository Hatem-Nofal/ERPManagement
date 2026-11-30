using Volo.Abp.Modularity;

namespace ERPManagement;

public abstract class ERPManagementApplicationTestBase<TStartupModule> : ERPManagementTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
