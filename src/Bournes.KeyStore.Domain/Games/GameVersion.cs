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

    protected GameVersion()
    {
    }

    public GameVersion(Guid id, Guid gameId)
        : this(gameId)
    {
        Id = id;
    }

    public GameVersion(Guid gameId)
    {
        GameId = gameId;
    }

    public GameVersion(Guid id, Guid gameId, string name, string description)
        : this(gameId, name, description)
    {
        Id = id;
    }

    public GameVersion(Guid gameId, string name, string description)
    {
        GameId = gameId;
        Name = name;
        Description = description;
    }

    internal void IncrementSalesAmount(int amount)
    {
        SalesAmount += amount;
    }

    internal void DecrementSalesAmount(int amount)
    {
        SalesAmount -= amount;
    }

    public Guid GameId { get; set; }
}