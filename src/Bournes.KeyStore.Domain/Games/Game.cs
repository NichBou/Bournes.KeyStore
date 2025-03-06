using System;
using System.Collections.Generic;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;

namespace Bournes.KeyStore.Games;

public class Game : Entity<Guid>, IHasCreationTime, IHasModificationTime
{
    public const int MaxNameLength = 30;
    public const int MaxDescriptionLength = 10000;
    public const int MaxImageUrlLength = 300;
    
    public string Name { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string? ImageUrl { get; set; }
    
    protected Game() {}

    public Game(Guid id, string name, DateTime releaseDate, string? imageUrl = null)
    : this(name, releaseDate, imageUrl)
    {
        Id = id;
    }

    public Game(string name, DateTime releaseDate, string? imageUrl = null)
    {
        Name = name;
        ReleaseDate = releaseDate;
        ImageUrl = imageUrl;
    }
    
    public List<GameVersion> GameVersions { get; set; } = [];
    
    public Guid DeveloperId { get; set; }
    public Developer Developer { get; set; }
    
    public Guid PublisherId { get; set; }
    public Publisher Publisher { get; set; }
    
    public ICollection<Genre> Genres { get; set; } = [];
    public ICollection<GameVersion> Versions { get; set; } = [];
    
    public DateTime CreationTime { get; }
    public DateTime? LastModificationTime { get; }
}