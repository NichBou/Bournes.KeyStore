using Bournes.KeyStore.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Bournes.KeyStore.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(KeyStoreEntityFrameworkCoreModule),
    typeof(KeyStoreApplicationContractsModule)
)]
public class KeyStoreDbMigratorModule : AbpModule
{
}
