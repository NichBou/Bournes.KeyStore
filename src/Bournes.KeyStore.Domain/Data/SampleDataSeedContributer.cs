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
    private const string GtaVDescription =
        "Grand Theft Auto V für PC ist ein Action-Abenteuerspiel, " +
        "das fünfte in der GTA-Serie. Wie bei den anderen Spielen der " +
        "Serie erhältst Du Punkte, indem Du Verbrechen begehst. Der Spieler " +
        "kann wiederholt zwischen den Leben der drei Hauptfiguren wechseln, " +
        "die versuchen, einer entschlossenen Regierungsbehörde auszuweichen " +
        "und Überfälle zu begehen. Du kannst nicht nur einen Charakter die " +
        "ganze Zeit spielen. Die Erzählung des Spiels springt von einem Charakter zum nächsten.";

    private const string Fs25Description =
        "Landwirtschafts-Simulator 25 lädt dich zu einem entspannten Farmleben ein. " +
        "Ob du dein Agrarimperium im Alleingang oder kooperativ im Multiplayer aufbaust " +
        "- es ist deine Farm, du entscheidest!This Farm is Your Farm!Errichte einen Hof " +
        "an gewundenen Flüssen und historischen Getreidespeichern in Nordamerika, umgeben " +
        "von Teichen in Mitteleuropa oder in einer üppigen ostasiatischen Landschaft mit" +
        " Reisfeldern in der Nähe einer neonbeleuchteten Hafenstadt. Baue Feldfrüchte an," +
        " kümmere dich um Tier...";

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
        await SeedGtaVAsync();
        await SeedFs2025Async();
    }

    private async Task SeedGtaVAsync()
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
                Processor =
                    "Intel Core 2 Quad CPU Q6600 @ 2.40GHz (4 CPUs) / AMD Phenom 9850 Quad-Core Processor (4 CPUs) @ 2.5GHz",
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

    private async Task SeedFs2025Async()
    {
        var game = new Game(
            "Landwirtschafts-Simulator 25",
            Fs25Description,
            "Giants Software",
            "Giants Software",
            new DateTime(2024, 11, 12))
        {
            MinimumRequirements = new Requirements
            {
                OS = "Windows 10 64 bit",
                Processor = "Intel Core i5-6400, AMD Ryzen 5 1400, or better",
                MemoryInGB = 8,
                Graphics =
                    "Nvidia GeForce GTX 1050Ti, AMD Radeon RX 470 graphics card or better (min 3GB VRAM, DX12 support)",
                DirectX = "Version 12",
                Network = "Broadband Internet connection",
                StorageInGB = 45,
                SoundCard = "Sound card"
            },
            RecommendedRequirements = new Requirements
            {
                OS = "Windows 10 64 bit",
                Processor = "Intel Core i7-10700, AMD Ryzen 7 3800X, or better",
                MemoryInGB = 12,
                Graphics =
                    "Nvidia GeForce RTX 2070, AMD Radeon RX 5700 XT, Intel Arc A750 graphics card or better (min 8GB VRAM, DX12 support)",
                DirectX = "Version 12",
                Network = "Broadband Internet connection",
                StorageInGB = 45,
                SoundCard = "Sound card"
            }
        };

        await gameRepository.InsertAsync(game);
    }
}