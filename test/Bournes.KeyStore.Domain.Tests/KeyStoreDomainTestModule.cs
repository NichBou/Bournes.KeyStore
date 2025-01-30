using Volo.Abp.Modularity;

namespace Bournes.KeyStore;

[DependsOn(
    typeof(KeyStoreDomainModule),
    typeof(KeyStoreTestBaseModule)
)]
public class KeyStoreDomainTestModule : AbpModule
{

}
