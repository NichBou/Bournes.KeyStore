using System;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.Platforms;

public class Platform : Entity<Guid>
{
    /*
    Steam
    EA
    Rockstar
    EpicGames
    GOG
    BattleNet
    MicrosoftStore
    UbisoftConnect

    Playstation4
    Playstation5

    XboxOne
    XboxSeriesXS

    NintendoSwitch
     */
    
    public const int MaxNameLength = 50;
    
    public string Name { get; set; }
    public PlatformCategory Category { get; set; }
}