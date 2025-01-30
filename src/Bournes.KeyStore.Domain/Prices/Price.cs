using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.Prices;

public class Price : Entity<Guid>, ISoftDelete
{
    public decimal Value { get; set; }
    public DateTime? ExpiryDate { get; set; }
    
    public Guid GameVersionId { get; set; }
    
    public bool IsDeleted { get; }
}