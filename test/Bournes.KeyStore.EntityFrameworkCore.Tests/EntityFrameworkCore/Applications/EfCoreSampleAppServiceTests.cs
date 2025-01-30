using Bournes.KeyStore.Samples;
using Xunit;

namespace Bournes.KeyStore.EntityFrameworkCore.Applications;

[Collection(KeyStoreTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<KeyStoreEntityFrameworkCoreTestModule>
{

}
