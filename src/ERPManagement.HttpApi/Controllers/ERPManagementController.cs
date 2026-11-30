using ERPManagement.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace ERPManagement.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class ERPManagementController : AbpControllerBase
{
    protected ERPManagementController()
    {
        LocalizationResource = typeof(ERPManagementResource);
    }
}
