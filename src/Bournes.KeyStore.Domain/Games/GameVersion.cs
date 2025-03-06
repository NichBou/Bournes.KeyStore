using System;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.Games;

public class GameVersion : Entity<Guid>
{
    public const int MaxNameLength = 100;
    public const int MaxDescriptionLength = 10000;

    public string? Name { get; set; }
    public string Description { get; set; }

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

    public Guid GameId { get; set; }
}