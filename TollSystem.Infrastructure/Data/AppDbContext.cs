using Microsoft.EntityFrameworkCore;
using TollSystem.TollManagement.Entities;

namespace TollSystem.Infrastructure.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<TollLog> TollLogs => Set<TollLog>();

    public DbSet<TollPlaza> TollPlazas => Set<TollPlaza>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TollPlaza>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Name).IsRequired().HasMaxLength(200);
            e.Property(p => p.Location).IsRequired().HasMaxLength(500);
            e.Property(p => p.CreatedBy).HasMaxLength(256);
            e.Property(p => p.LastModifiedBy).HasMaxLength(256);
            e.Property(p => p.DeletedBy).HasMaxLength(256);
            e.Property(p => p.CreatedOnUtc).HasColumnName("CreatedAtUtc");
            e.Property(p => p.LastModifiedOnUtc).HasColumnName("UpdatedAtUtc");
            e.Property(p => p.DeletedOnUtc).HasColumnName("DeletedAtUtc");
            e.HasQueryFilter(p => !p.IsDeleted);
        });

        modelBuilder.Entity<TollLog>(e =>
        {
            e.HasKey(l => l.Id);
            e.Property(l => l.LicensePlate).IsRequired().HasMaxLength(32);
            e.Property(l => l.TollFee).HasPrecision(18, 2);
            e.Property(l => l.CreatedBy).HasMaxLength(256);
            e.Property(l => l.LastModifiedBy).HasMaxLength(256);
            e.Property(l => l.DeletedBy).HasMaxLength(256);
            e.Property(l => l.CreatedOnUtc).HasColumnName("CreatedAtUtc");
            e.Property(l => l.LastModifiedOnUtc).HasColumnName("UpdatedAtUtc");
            e.Property(l => l.DeletedOnUtc).HasColumnName("DeletedAtUtc");

            e.HasIndex(l => l.TollPlazaId);
            e.HasIndex(l => l.CreatedOnUtc);

            e.HasOne(l => l.TollPlaza)
                .WithMany()
                .HasForeignKey(l => l.TollPlazaId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasQueryFilter(l => !l.IsDeleted);
        });

        base.OnModelCreating(modelBuilder);
    }
}
