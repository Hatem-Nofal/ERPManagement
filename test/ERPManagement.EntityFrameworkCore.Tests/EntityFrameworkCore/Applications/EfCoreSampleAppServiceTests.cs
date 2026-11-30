using ERPManagement.Samples;
using Xunit;

namespace ERPManagement.EntityFrameworkCore.Applications;

[Collection(ERPManagementTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<ERPManagementEntityFrameworkCoreTestModule>
{

}
