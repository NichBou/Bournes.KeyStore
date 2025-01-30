using Volo.Abp.Modularity;

namespace Bournes.KeyStore;

/* Inherit from this class for your domain layer tests. */
public abstract class KeyStoreDomainTestBase<TStartupModule> : KeyStoreTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
