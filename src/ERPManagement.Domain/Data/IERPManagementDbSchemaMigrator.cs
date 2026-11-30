using System.Threading.Tasks;

namespace ERPManagement.Data;

public interface IERPManagementDbSchemaMigrator
{
    Task MigrateAsync();
}
