using Volo.Abp.Modularity;

namespace Bournes.KeyStore;

public abstract class KeyStoreApplicationTestBase<TStartupModule> : KeyStoreTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
