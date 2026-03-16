using Ignyte.MOTB.DataLayer.LogViewer.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ignyte.MOTB.DataLayer.LogViewer;

public class MotbLogDbContext(DbContextOptions<MotbLogDbContext> options)
    : DbContext(options)
{
    public DbSet<LogEntry> Logs => Set<LogEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LogEntry>(e =>
        {
            e.ToTable("Logs");
            e.HasKey(x => x.Id);
            e.Property(x => x.Properties).HasColumnType("xml");
        });
    }
}
