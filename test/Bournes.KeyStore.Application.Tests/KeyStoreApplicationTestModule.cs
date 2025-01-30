using Volo.Abp.Modularity;

namespace Bournes.KeyStore;

[DependsOn(
    typeof(KeyStoreApplicationModule),
    typeof(KeyStoreDomainTestModule)
)]
public class KeyStoreApplicationTestModule : AbpModule
{

}
