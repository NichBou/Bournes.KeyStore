using System;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;

namespace Bournes.KeyStore.Transactions;

public class Transaction : Entity<Guid>, IHasCreationTime
{
    public Guid PriceId { get; set; }
    public Guid GameKeyId { get; set; }
    public Guid? SpecialOfferId { get; set; }

    protected Transaction()
    {
    }

    public Transaction(Guid id, Guid priceId, Guid gameKeyId, Guid? specialOfferId = null)
        : this(priceId, gameKeyId, specialOfferId)
    {
        Id = id;
    }

    public Transaction(Guid priceId, Guid gameKeyId, Guid? specialOfferId = null)
    {
        PriceId = priceId;
        GameKeyId = gameKeyId;
        SpecialOfferId = specialOfferId;
    }

    public DateTime CreationTime { get; }
}