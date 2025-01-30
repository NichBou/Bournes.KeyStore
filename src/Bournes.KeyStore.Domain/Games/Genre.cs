using System;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.Games;

public class Genre : Entity<Guid>
{
    public const int MaxNameLength = 30;
    
    public string Name { get; set; }
}