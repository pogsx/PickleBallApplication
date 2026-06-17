using MediatR;
using Microsoft.EntityFrameworkCore;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;
using PickleQ.Domain.Enums;

namespace PickleQ.Application.Features.Games;

public record PauseGameCommand(Guid GameId, bool Resume) : IRequest<Result>;

public class PauseGameHandler(IAppDbContext db, IClock clock) : IRequestHandler<PauseGameCommand, Result>
{
    public async Task<Result> Handle(PauseGameCommand r, CancellationToken ct)
    {
        var game = await db.Games.FirstOrDefaultAsync(g => g.Id == r.GameId, ct);
        if (game is null) return Result.Failure("Game not found.");

        var now = clock.UtcNow;
        if (r.Resume)
        {
            if (game.PausedAt is null) return Result.Failure("Game is not paused.");
            game.PausedTotalSeconds += (int)Math.Max(0, (now - game.PausedAt.Value).TotalSeconds);
            game.PausedAt = null;
            game.Status = GameStatus.InProgress;
        }
        else
        {
            if (game.PausedAt is not null) return Result.Failure("Game is already paused.");
            game.PausedAt = now;
            game.Status = GameStatus.Paused;
        }

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
