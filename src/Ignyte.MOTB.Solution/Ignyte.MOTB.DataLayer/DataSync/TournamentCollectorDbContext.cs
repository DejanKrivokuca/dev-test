using Ignyte.MOTB.DataLayer.DataSync.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ignyte.MOTB.DataLayer.DataSync;

public class TournamentCollectorDbContext(DbContextOptions<TournamentCollectorDbContext> options)
    : DbContext(options)
{
    public DbSet<TcConference> Conferences => Set<TcConference>();
    public DbSet<TcTeam> Teams => Set<TcTeam>();
    public DbSet<TcBracketTournament> BracketTournaments => Set<TcBracketTournament>();
    public DbSet<TcBracketGame> BracketGames => Set<TcBracketGame>();
    public DbSet<TcStanding> Standings => Set<TcStanding>();
    public DbSet<TcGame> Games => Set<TcGame>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TcConference>(e =>
        {
            e.ToTable("Conferences");
            e.HasKey(x => x.Id);
        });

        modelBuilder.Entity<TcTeam>(e =>
        {
            e.ToTable("Teams");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Conference).WithMany().HasForeignKey(x => x.ConferenceId);
        });

        modelBuilder.Entity<TcBracketTournament>(e =>
        {
            e.ToTable("BracketTournaments");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Conference).WithMany().HasForeignKey(x => x.ConferenceId);
        });

        modelBuilder.Entity<TcBracketGame>(e =>
        {
            e.ToTable("BracketGames");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.BracketTournament).WithMany().HasForeignKey(x => x.BracketTournamentId);
            e.HasOne(x => x.Team1).WithMany().HasForeignKey(x => x.Team1Id);
            e.HasOne(x => x.Team2).WithMany().HasForeignKey(x => x.Team2Id);
            e.HasOne(x => x.Winner).WithMany().HasForeignKey(x => x.WinnerId);
        });

        modelBuilder.Entity<TcStanding>(e =>
        {
            e.ToTable("Standings");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Team).WithMany().HasForeignKey(x => x.TeamId);
            e.HasOne(x => x.Conference).WithMany().HasForeignKey(x => x.ConferenceId);
        });

        modelBuilder.Entity<TcGame>(e =>
        {
            e.ToTable("Games");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.HomeTeam).WithMany().HasForeignKey(x => x.HomeTeamId);
            e.HasOne(x => x.AwayTeam).WithMany().HasForeignKey(x => x.AwayTeamId);
        });
    }
}
