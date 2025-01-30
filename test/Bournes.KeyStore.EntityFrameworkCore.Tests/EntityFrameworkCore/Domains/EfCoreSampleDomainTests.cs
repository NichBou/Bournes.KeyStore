using Bournes.KeyStore.Samples;
using Xunit;

namespace Bournes.KeyStore.EntityFrameworkCore.Domains;

[Collection(KeyStoreTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<KeyStoreEntityFrameworkCoreTestModule>
{

}
