using System;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.Prices;

public class SpecialOffer : Entity<Guid>, IHasCreationTime
{
    public decimal Multiplier { get; set; }
    public DateTime ExpiryDate { get; set; }

    protected SpecialOffer()
    {
    }

    public SpecialOffer(Guid id, decimal multiplier, DateTime expiryDate, Guid priceId)
        : this(multiplier, expiryDate, priceId)
    {
        Id = id;
    }

    public SpecialOffer(decimal multiplier, DateTime expiryDate, Guid priceId)
    {
        Multiplier = multiplier;
        ExpiryDate = expiryDate;
        PriceId = priceId;
    }

    public Guid PriceId { get; set; }
    public DateTime CreationTime { get; }
}