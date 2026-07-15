using Microsoft.EntityFrameworkCore;
using WildWatch.ApiService.Models;

namespace WildWatch.ApiService.Data;

public class WildWatchDbContext : DbContext
{
    public WildWatchDbContext(DbContextOptions<WildWatchDbContext> options) : base(options)
    {
    }

    public DbSet<Species> Species => Set<Species>();
    public DbSet<Sighting> Sightings => Set<Sighting>();
    public DbSet<Photo> Photos => Set<Photo>();
    public DbSet<Badge> Badges => Set<Badge>();
    public DbSet<AwardedBadge> AwardedBadges => Set<AwardedBadge>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Species>(entity =>
        {
            entity.Property(s => s.CommonName).HasMaxLength(200);
            entity.Property(s => s.ScientificName).HasMaxLength(200);
        });

        modelBuilder.Entity<Sighting>(entity =>
        {
            entity.HasOne(s => s.Species)
                .WithMany(sp => sp.Sightings)
                .HasForeignKey(s => s.SpeciesId);

            entity.HasMany(s => s.Photos)
                .WithOne(p => p.Sighting)
                .HasForeignKey(p => p.SightingId);
        });

        modelBuilder.Entity<Badge>(entity =>
        {
            entity.Property(b => b.Code).HasMaxLength(50);
        });

        modelBuilder.Entity<AwardedBadge>(entity =>
        {
            entity.HasOne(a => a.Badge)
                .WithMany(b => b.AwardedBadges)
                .HasForeignKey(a => a.BadgeId);
        });
    }
}
