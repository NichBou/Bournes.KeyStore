using System;
using System.Collections.Generic;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.Games;

public class Game : Entity<Guid>, IHasCreationTime, IHasModificationTime
{
    public const int MaxNameLength = 30;
    public const int MaxDescriptionLength = 10000;
    public const int MaxDeveloperLength = 50;
    public const int MaxPublisherLength = 50;
    
    public string Name { get; set; }
    public string? Description { get; set; }
    
    public string Developer { get; set; }
    public string Publisher { get; set; }
    
    public Requirements? MinimumRequirements { get; set; }
    public Requirements? RecommendedRequirements { get; set; }
    
    public DateTime ReleaseDate { get; set; }

    protected Game() {}

    public Game(Guid id, string name, string description, string developer, string publisher, DateTime releaseDate)
    : this(name, description, developer, publisher, releaseDate)
    {
        Id = id;
    }

    public Game(string name, string description, string developer, string publisher, DateTime releaseDate)
    {
        Name = name;
        Description = description;
        Developer = developer;
        Publisher = publisher;
        ReleaseDate = releaseDate;
    }
    
    public ICollection<Genre> Genres { get; set; } = [];
    public ICollection<GameVersion> Versions { get; set; } = [];
    
    public DateTime CreationTime { get; }
    public DateTime? LastModificationTime { get; }
}