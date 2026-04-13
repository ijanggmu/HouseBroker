using HouseBroker.Domain.Entities;
using HouseBroker.Application.Abstractions.Security;
using HouseBroker.Domain.Common;
using HouseBroker.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HouseBroker.Infrastructure.Persistence;

/// <summary>
/// EF Core boundary for MSSQL. Identity users live alongside domain aggregates.
/// </summary>
public sealed class AppDbContext : IdentityDbContext<ApplicationUser>
{
    private readonly ICurrentUserContext _currentUser;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUserContext currentUser) : base(options)
    {
        _currentUser = currentUser;
    }

    public DbSet<PropertyListing> PropertyListings => Set<PropertyListing>();

    public DbSet<PropertyImage> PropertyImages => Set<PropertyImage>();

    public DbSet<CommissionRateRule> CommissionRateRules => Set<CommissionRateRule>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<PropertyListing>(entity =>
        {
            entity.HasKey(x => x.Id);
            ConfigureAuditable(entity);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(8000).IsRequired();
            entity.Property(x => x.Location).HasMaxLength(500).IsRequired();
            entity.Property(x => x.City).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Country).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Features).HasMaxLength(4000).IsRequired();
            entity.Property(x => x.Price).HasPrecision(18, 2);
            entity.Property(x => x.AreaSquareFeet).HasPrecision(18, 2);
            entity.Property(x => x.EstimatedCommissionRatePercent).HasPrecision(9, 4);
            entity.Property(x => x.EstimatedCommissionAmount).HasPrecision(18, 2);
            entity.Property(x => x.CommissionRuleVersion).IsRequired();
            entity.Property(x => x.BrokerDisplayName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.BrokerEmail).HasMaxLength(256).IsRequired();
            entity.Property(x => x.BrokerPhone).HasMaxLength(50);
            entity.HasIndex(x => new { x.City, x.PropertyType, x.Price });
            entity.HasIndex(x => x.BrokerId);

            entity.HasMany(x => x.Images)
                .WithOne(x => x.PropertyListing)
                .HasForeignKey(x => x.PropertyListingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<PropertyImage>(entity =>
        {
            entity.HasKey(x => x.Id);
            ConfigureAuditable(entity);
            entity.Property(x => x.Url).HasMaxLength(2000).IsRequired();
        });

        builder.Entity<CommissionRateRule>(entity =>
        {
            entity.HasKey(x => x.Id);
            ConfigureAuditable(entity);
            entity.Property(x => x.SlabKey).HasMaxLength(128).IsRequired();
            entity.Property(x => x.RatePercent).HasPrecision(9, 4);
            entity.HasIndex(x => new { x.SlabKey, x.Version }).IsUnique();
            entity.HasIndex(x => new { x.SlabKey, x.IsActive, x.EffectiveFromUtc });
        });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditFields();
        return await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public override int SaveChanges()
    {
        ApplyAuditFields();
        return base.SaveChanges();
    }

    private void ApplyAuditFields()
    {
        var now = DateTimeOffset.UtcNow;
        var actor = _currentUser.UserIdOrSystem;

        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.Entity is not IAuditableEntity auditable)
            {
                continue;
            }

            if (entry.State == EntityState.Added)
            {
                auditable.CreatedOnUtc = now;
                auditable.CreatedBy = actor;
                auditable.LastUpdatedOnUtc = now;
                auditable.LastUpdatedBy = actor;
            }
            else if (entry.State == EntityState.Modified)
            {
                auditable.LastUpdatedOnUtc = now;
                auditable.LastUpdatedBy = actor;
                entry.Property(nameof(IAuditableEntity.CreatedOnUtc)).IsModified = false;
                entry.Property(nameof(IAuditableEntity.CreatedBy)).IsModified = false;
            }
        }
    }

    private static void ConfigureAuditable<T>(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<T> entity)
        where T : class, IAuditableEntity
    {
        entity.Property(x => x.CreatedOnUtc).IsRequired();
        entity.Property(x => x.CreatedBy).HasMaxLength(256).IsRequired();
        entity.Property(x => x.LastUpdatedBy).HasMaxLength(256);
    }
}
