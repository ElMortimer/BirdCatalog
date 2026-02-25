using Microsoft.EntityFrameworkCore;
using BirdCatalog.Data.Entities;

namespace BirdCatalog.Data;

public class BirdDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Bird> Birds => Set<Bird>();
    public DbSet<BirdSighting> BirdSightings => Set<BirdSighting>();


    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "birds.db"
        );

        options.UseSqlite($"Data Source={dbPath}");
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Bird>()
            .HasMany(b => b.Sightings)
            .WithOne(s => s.Bird)
            .HasForeignKey(s => s.BirdId);

        modelBuilder.Entity<BirdSighting>()
            .HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId);

    }
}