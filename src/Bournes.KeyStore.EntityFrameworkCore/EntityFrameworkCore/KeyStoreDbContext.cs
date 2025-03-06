using Bournes.KeyStore.GameKeys;
using Bournes.KeyStore.Games;
using Bournes.KeyStore.Platforms;
using Bournes.KeyStore.Prices;
using Bournes.KeyStore.Transactions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace Bournes.KeyStore.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class KeyStoreDbContext(DbContextOptions<KeyStoreDbContext> options) :
    AbpDbContext<KeyStoreDbContext>(options),
    ITenantManagementDbContext,
    IIdentityDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */
    public DbSet<Game> Games { get; set; }
    public DbSet<GameVersion> GameVersions { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<GameKey> GameKeys { get; set; }
    public DbSet<Platform> Platforms { get; set; }
    public DbSet<Price> Prices { get; set; }
    public DbSet<Transaction> Transactions { get; set; }

    #region Entities from the modules

    // Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }

    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureTenantManagement();
        builder.ConfigureBlobStoring();

        builder.Entity<Game>(entity =>
        {
            entity.ToTable(KeyStoreConsts.DbTablePrefix + "Games", KeyStoreConsts.DbSchema);
            entity.ConfigureByConvention();

            entity.Property(x => x.Name)
                .HasMaxLength(Game.MaxNameLength)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasMaxLength(Game.MaxDescriptionLength)
                .IsRequired(false);

            entity.Property(x => x.Developer)
                .HasMaxLength(Game.MaxDeveloperLength)
                .IsRequired();

            entity.Property(x => x.Publisher)
                .HasMaxLength(Game.MaxPublisherLength)
                .IsRequired();
            
            entity.ComplexProperty(x => x.MinimumRequirements).IsRequired();
            entity.ComplexProperty(x => x.RecommendedRequirements).IsRequired();

            entity.HasMany(x => x.Versions);
            entity.HasMany(x => x.Genres);
        });

        builder.Entity<GameVersion>(entity =>
        {
            entity.ToTable(KeyStoreConsts.DbTablePrefix + "GameVersions", KeyStoreConsts.DbSchema);
            entity.ConfigureByConvention();

            entity.Property(x => x.Name)
                .HasMaxLength(GameVersion.MaxNameLength)
                .IsRequired(false);

            entity.Property(x => x.Description)
                .HasMaxLength(GameVersion.MaxDescriptionLength)
                .IsRequired(false);
        });
        
        builder.Entity<Genre>(entity =>
        {
            entity.ToTable(KeyStoreConsts.DbTablePrefix + "Genres", KeyStoreConsts.DbSchema);
            entity.ConfigureByConvention();

            entity.Property(x => x.Name)
                .HasMaxLength(Genre.MaxNameLength)
                .IsRequired();
        });
        
        builder.Entity<Platform>(entity =>
        {
            entity.ToTable(KeyStoreConsts.DbTablePrefix + "Platforms", KeyStoreConsts.DbSchema);
            entity.ConfigureByConvention();

            entity.Property(x => x.Name)
                .HasMaxLength(Genre.MaxNameLength)
                .IsRequired();

            entity.Property(x => x.Category)
                .HasConversion<int>();
        });
        
        builder.Entity<Price>(entity =>
        {
            entity.ToTable(KeyStoreConsts.DbTablePrefix + "Prices", KeyStoreConsts.DbSchema);
            entity.ConfigureByConvention();

            entity.Property(x => x.Value)
                .HasPrecision(8,2)
                .IsRequired();
            entity.Property(x => x.ExpiryDate).IsRequired(false);

            entity.HasOne<GameVersion>()
                .WithMany()
                .HasForeignKey(x => x.GameVersionId);
        });
        
        builder.Entity<Transaction>(entity =>
        {
            entity.ToTable(KeyStoreConsts.DbTablePrefix + "Transactions", KeyStoreConsts.DbSchema);
            entity.ConfigureByConvention();

            entity.HasOne<Price>()
                .WithMany()
                .HasForeignKey(x => x.PriceId);
        });
    }
}
