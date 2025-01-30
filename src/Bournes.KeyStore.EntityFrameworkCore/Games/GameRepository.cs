using System;
using System.Threading;
using System.Threading.Tasks;
using Bournes.KeyStore.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Bournes.KeyStore.Games;

public class GameRepository(
    IDbContextProvider<KeyStoreDbContext> dbContextProvider,
    IRepository<GameVersion, Guid> gameVersionRepository
    ) : EfCoreRepository<KeyStoreDbContext, Game, Guid>(dbContextProvider), IGameRepository
{
    public override async Task<Game> InsertAsync(Game entity, bool autoSave = false, CancellationToken cancellationToken = new CancellationToken())
    {
        var result = await base.InsertAsync(entity, autoSave, cancellationToken);
        
        await gameVersionRepository.InsertAsync(
            new GameVersion(result.Id), 
            cancellationToken: cancellationToken);
        
        return result;
    }
}