using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Bournes.KeyStore.Data;
using Volo.Abp.DependencyInjection;

namespace Bournes.KeyStore.EntityFrameworkCore;

public class EntityFrameworkCoreKeyStoreDbSchemaMigrator
    : IKeyStoreDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreKeyStoreDbSchemaMigrator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolving the KeyStoreDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<KeyStoreDbContext>()
            .Database
            .MigrateAsync();
    }
}
