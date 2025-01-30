using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.GameKeys;

public class GameKey : Entity<Guid>, ISoftDelete
{
    public const int MaxKeyValueLength = 255;
    
    public string Key { get; set; }
    
    public Guid GameVersionId { get; set; }
    public Guid PlatformId { get; set; }
    
    public bool IsDeleted { get; }
}