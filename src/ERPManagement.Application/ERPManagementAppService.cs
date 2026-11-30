using ERPManagement.Localization;
using Volo.Abp.Application.Services;

namespace ERPManagement;

/* Inherit your application services from this class.
 */
public abstract class ERPManagementAppService : ApplicationService
{
    protected ERPManagementAppService()
    {
        LocalizationResource = typeof(ERPManagementResource);
    }
}
