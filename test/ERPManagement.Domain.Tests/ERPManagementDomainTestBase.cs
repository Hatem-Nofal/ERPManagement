using Volo.Abp.Modularity;

namespace ERPManagement;

/* Inherit from this class for your domain layer tests. */
public abstract class ERPManagementDomainTestBase<TStartupModule> : ERPManagementTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
