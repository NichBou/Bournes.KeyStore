using System;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.Games;

public class Developer : Entity<Guid>
{
    public const int MaxNameLength = 50;
    
    public string Name { get; set; }
}