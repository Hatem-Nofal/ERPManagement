using ERPManagement.Samples;
using Xunit;

namespace ERPManagement.EntityFrameworkCore.Domains;

[Collection(ERPManagementTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<ERPManagementEntityFrameworkCoreTestModule>
{

}
