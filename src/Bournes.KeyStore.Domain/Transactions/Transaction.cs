using System;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Entities.Auditing;

namespace Bournes.KeyStore.Transactions;

public class Transaction : CreationAuditedEntity<Guid>
{
    public Guid PriceId { get; set; }
}