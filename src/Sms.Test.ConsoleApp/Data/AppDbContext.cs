using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Sms.Test.ConsoleApp.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<MenuItemEntity> MenuItems => Set<MenuItemEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<MenuItemEntity>();
        entity.ToTable("menu_items");
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasMaxLength(64);
        entity.Property(e => e.Article).HasMaxLength(64);
        entity.Property(e => e.Name).HasMaxLength(512);
        entity.Property(e => e.Price).HasPrecision(18, 3);
        entity.Property(e => e.FullPath).HasMaxLength(1024);

        var comparer = new ValueComparer<List<string>>(
            (a, b) => a!.SequenceEqual(b!),
            v => v.Aggregate(0, (h, s) => HashCode.Combine(h, s.GetHashCode())),
            v => v.ToList());

        entity.Property(e => e.Barcodes)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>())
            .Metadata.SetValueComparer(comparer);
    }
}
