using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using PickleQ.Domain.Entities;

namespace PickleQ.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<Session> Sessions { get; }
    DbSet<Court> Courts { get; }
    DbSet<Player> Players { get; }
    DbSet<Game> Games { get; }
    DbSet<GamePlayer> GamePlayers { get; }

    DatabaseFacade Database { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
