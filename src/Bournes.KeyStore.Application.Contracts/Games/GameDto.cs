using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Auditing;

namespace Bournes.KeyStore.Games;

public class GameDto : EntityDto<Guid>, IHasCreationTime, IHasModificationTime
{
    public string Name { get; set; }
    public string? Description { get; set; }
    
    public string Developer { get; set; }
    public string Publisher { get; set; }
    
    public RequirementsDto? MinimumRequirements { get; set; }
    public RequirementsDto? RecommendedRequirements { get; set; }
    
    public DateTime CreationTime { get; }
    public DateTime? LastModificationTime { get; }
}