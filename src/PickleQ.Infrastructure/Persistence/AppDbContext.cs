using Microsoft.EntityFrameworkCore;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Domain.Entities;

namespace PickleQ.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options), IAppDbContext
{
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Court> Courts => Set<Court>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Game> Games => Set<Game>();
    public DbSet<GamePlayer> GamePlayers => Set<GamePlayer>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Session>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
            e.HasMany(x => x.Courts).WithOne(c => c.Session!).HasForeignKey(c => c.SessionId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Players).WithOne(p => p.Session!).HasForeignKey(p => p.SessionId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Games).WithOne().HasForeignKey(g => g.SessionId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Court>(e =>
        {
            e.Property(x => x.Label).HasMaxLength(60);
            e.HasIndex(x => new { x.SessionId, x.Number }).IsUnique();
        });

        b.Entity<Player>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
            e.Property(x => x.Phone).HasMaxLength(40);
            e.HasIndex(x => new { x.SessionId, x.State });
        });

        b.Entity<Game>(e =>
        {
            e.HasOne<Court>().WithMany().HasForeignKey(x => x.CourtId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(x => x.GamePlayers).WithOne(gp => gp.Game!).HasForeignKey(gp => gp.GameId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<GamePlayer>(e =>
        {
            e.HasOne(gp => gp.Player).WithMany().HasForeignKey(gp => gp.PlayerId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.GameId, x.PlayerId }).IsUnique();
        });

        base.OnModelCreating(b);
    }
}
