using Microsoft.Extensions.Localization;
using ERPManagement.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace ERPManagement;

[Dependency(ReplaceServices = true)]
public class ERPManagementBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<ERPManagementResource> _localizer;

    public ERPManagementBrandingProvider(IStringLocalizer<ERPManagementResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
