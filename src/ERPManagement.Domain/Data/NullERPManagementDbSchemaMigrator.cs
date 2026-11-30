using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace ERPManagement.Data;

/* This is used if database provider does't define
 * IERPManagementDbSchemaMigrator implementation.
 */
public class NullERPManagementDbSchemaMigrator : IERPManagementDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
