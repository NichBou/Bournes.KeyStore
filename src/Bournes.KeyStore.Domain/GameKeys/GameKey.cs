using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.GameKeys;

public class GameKey : Entity<Guid>, ISoftDelete
{
    public const int MaxKeyValueLength = 255;
    
    public string Key { get; set; }

    protected GameKey() { }

    public GameKey(Guid id, string key, Guid gameVersionPlatformId) : this(key, gameVersionPlatformId)
    {
        Id = id;
    }

    public GameKey(string key, Guid gameVersionPlatformId)
    {
        Key = key;
        GameVersionPlatformId = gameVersionPlatformId;
    }
    
    public Guid GameVersionPlatformId { get; set; }
    public bool IsDeleted { get; }
}