using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace Bournes.KeyStore.Data;

/* This is used if database provider does't define
 * IKeyStoreDbSchemaMigrator implementation.
 */
public class NullKeyStoreDbSchemaMigrator : IKeyStoreDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
