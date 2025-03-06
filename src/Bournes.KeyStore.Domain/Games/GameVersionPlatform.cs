using System;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.Games;

public class GameVersionPlatform : Entity<Guid>
{
    public Requirements? MinimumRequirements { get; set; }
    public Requirements? RecommendedRequirements { get; set; }

    public long SalesAmount { get; private set; }

    protected GameVersionPlatform()
    {
    }

    public GameVersionPlatform(
        Guid id, 
        Requirements minimumRequirements, 
        Requirements recommendedRequirements,
        long salesAmount, 
        Guid gameVersionId,
        Guid platformId
        ) : this(minimumRequirements, recommendedRequirements, salesAmount, gameVersionId, platformId)
    {
        Id = id;
    }

    public GameVersionPlatform(
        Requirements minimumRequirements, 
        Requirements recommendedRequirements,
        long salesAmount, 
        Guid gameVersionId,
        Guid platformId)
    {
        MinimumRequirements = minimumRequirements;
        RecommendedRequirements = recommendedRequirements;
        SalesAmount = salesAmount;
        GameVersionId = gameVersionId;
        PlatformId = platformId;
    }

    public Guid GameVersionId { get; set; }
    public Guid PlatformId { get; set; }
}