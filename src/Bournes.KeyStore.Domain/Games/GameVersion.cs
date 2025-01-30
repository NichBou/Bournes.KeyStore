using System;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.Games;

public class GameVersion : Entity<Guid>
{
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 200;
    
    public string? Name { get; internal set; }
    public string? Description { get; internal set; }

    public long SalesAmount { get; private set; }

    internal void IncrementSalesAmount(int amount)
    {
        SalesAmount += amount;
    }
    
    internal void DecrementSalesAmount(int amount)
    {
        SalesAmount -= amount;
    }
}