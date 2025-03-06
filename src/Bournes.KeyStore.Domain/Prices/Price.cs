using System;
using Volo.Abp;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.Prices;

public class Price : Entity<Guid>, IHasCreationTime
{
    public decimal Value { get; set; }

    protected Price() { }

    public Price(Guid id, decimal value, Guid gameVersionId) : this(value, gameVersionId)
    {
        Id = id;
    }

    public Price(decimal value, Guid gameVersionId)
    {
        Value = value;
        GameVersionId = gameVersionId;
    }
    
    public Guid GameVersionId { get; set; }
    public DateTime CreationTime { get; }
}