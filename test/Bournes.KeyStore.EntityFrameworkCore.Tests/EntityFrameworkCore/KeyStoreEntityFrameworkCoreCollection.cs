using Xunit;

namespace Bournes.KeyStore.EntityFrameworkCore;

[CollectionDefinition(KeyStoreTestConsts.CollectionDefinitionName)]
public class KeyStoreEntityFrameworkCoreCollection : ICollectionFixture<KeyStoreEntityFrameworkCoreFixture>
{

}
