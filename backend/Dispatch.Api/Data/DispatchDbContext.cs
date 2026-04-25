using Dispatch.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Dispatch.Api.Data;

public class DispatchDbContext : DbContext
{
    public DispatchDbContext(DbContextOptions<DispatchDbContext> options) : base(options)
    {
    }

    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Assignment> Assignments => Set<Assignment>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Incident>()
            .Property(i => i.Priority)
            .HasMaxLength(20);

        modelBuilder.Entity<Incident>()
            .Property(i => i.Status)
            .HasMaxLength(30);

        modelBuilder.Entity<Unit>()
            .HasIndex(u => u.UnitCode)
            .IsUnique();

        modelBuilder.Entity<Unit>()
            .Property(u => u.UnitCode)
            .HasMaxLength(20);

        modelBuilder.Entity<Unit>()
            .Property(u => u.UnitType)
            .HasMaxLength(20);

        modelBuilder.Entity<Unit>()
            .Property(u => u.Status)
            .HasMaxLength(30);

        modelBuilder.Entity<Assignment>()
            .HasOne(a => a.Incident)
            .WithMany()
            .HasForeignKey(a => a.IncidentId);

        modelBuilder.Entity<Assignment>()
            .HasOne(a => a.Unit)
            .WithMany()
            .HasForeignKey(a => a.UnitId);
    }
}
