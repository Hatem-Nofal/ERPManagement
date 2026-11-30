using Xunit;

namespace ERPManagement.EntityFrameworkCore;

[CollectionDefinition(ERPManagementTestConsts.CollectionDefinitionName)]
public class ERPManagementEntityFrameworkCoreCollection : ICollectionFixture<ERPManagementEntityFrameworkCoreFixture>
{

}
