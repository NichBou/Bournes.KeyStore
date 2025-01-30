using System.Threading.Tasks;

namespace Bournes.KeyStore.Data;

public interface IKeyStoreDbSchemaMigrator
{
    Task MigrateAsync();
}
