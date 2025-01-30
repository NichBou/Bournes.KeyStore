using System;
using System.Threading.Tasks;
using Bournes.KeyStore.Games;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;

namespace Bournes.KeyStore.Data;

public class SampleDataSeedContributer(
    IRepository<Game, Guid> gameRepository
    ) : IDataSeedContributor, ITransientDependency
{
    public const string GtaVDescription = "Grand Theft Auto V für PC ist ein Action-Abenteuerspiel, " +
                                          "das fünfte in der GTA-Serie. Wie bei den anderen Spielen der " +
                                          "Serie erhältst Du Punkte, indem Du Verbrechen begehst. Der Spieler " +
                                          "kann wiederholt zwischen den Leben der drei Hauptfiguren wechseln, " +
                                          "die versuchen, einer entschlossenen Regierungsbehörde auszuweichen " +
                                          "und Überfälle zu begehen. Du kannst nicht nur einen Charakter die " +
                                          "ganze Zeit spielen. Die Erzählung des Spiels springt von einem Charakter zum nächsten.";

    public async Task SeedAsync(DataSeedContext context)
    {
        if (await gameRepository.CountAsync() > 0)
        {
            return;
        }
        
        await SeedGamesAsync();
    }

    private async Task SeedGamesAsync()
    {
        var gtaV = new Game(
            "Grand Theft Auto V (GTA 5)",
            GtaVDescription,
            "Rockstar North",
            "Rockstar Games",
            new DateTime(2014, 05, 14))
        {
            MinimumRequirements = new Requirements
            {
                OS = "Windows 10 64 bit",
                Processor = "Intel Core 2 Quad CPU Q6600 @ 2.40GHz (4 CPUs) / AMD Phenom 9850 Quad-Core Processor (4 CPUs) @ 2.5GHz",
                MemoryInGB = 4,
                Graphics = "NVIDIA 9800 GT 1GB / AMD HD 4870 1GB (DX 10, 10.1, 11)",
                StorageInGB = 120,
                SoundCard = "100% DirectX 10 compatible"
            },
            RecommendedRequirements = new Requirements
            {
                OS = "Windows 10 64 bit",
                Processor = "Intel Core i5 3470 @ 3.2GHz (4 CPUs) / AMD X8 FX-8350 @ 4GHz (8 CPUs)",
                MemoryInGB = 8,
                Graphics = "NVIDIA GTX 660 2GB / AMD HD 7870 2GB",
                StorageInGB = 120,
                SoundCard = "100% DirectX 10 compatible"
            }
        };

        await gameRepository.InsertAsync(gtaV);
    }
}