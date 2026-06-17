using MediatR;
using Microsoft.EntityFrameworkCore;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;
using PickleQ.Application.Fairness;
using PickleQ.Application.Features.Courts;
using PickleQ.Application.Features.Queue;
using PickleQ.Domain.Enums;

namespace PickleQ.Application.Features.Games;

// WinningTeam: 1 or 2 to record a result, or null to end without a score.
public record EndGameCommand(Guid SessionId, Guid CourtId, int? WinningTeam = null) : IRequest<Result<QueueDto>>;

public class EndGameHandler(
    IAppDbContext db,
    IClock clock,
    IFairnessService fairness,
    ISender mediator,
    ISessionEventPublisher events) : IRequestHandler<EndGameCommand, Result<QueueDto>>
{
    public async Task<Result<QueueDto>> Handle(EndGameCommand r, CancellationToken ct)
    {
        var session = await db.Sessions.FirstOrDefaultAsync(s => s.Id == r.SessionId, ct);
        if (session is null) return Result<QueueDto>.Failure("Session not found.");

        var court = await db.Courts.FirstOrDefaultAsync(c => c.Id == r.CourtId && c.SessionId == r.SessionId, ct);
        if (court is null) return Result<QueueDto>.Failure("Court not found.");

        var game = await db.Games
            .Include(g => g.GamePlayers)
            .FirstOrDefaultAsync(g => g.CourtId == r.CourtId && g.Status == GameStatus.InProgress, ct);
        if (game is null) return Result<QueueDto>.Failure("No game in progress on this court.");

        var now = clock.UtcNow;
        var elapsed = Math.Max(0, (int)((game.PausedAt ?? now) - game.StartedAt).TotalSeconds - game.PausedTotalSeconds);

        await using (var tx = await db.Database.BeginTransactionAsync(ct))
        {
            game.Status = GameStatus.Completed;
            game.EndedAt = now;
            game.ElapsedSeconds = elapsed;

            var ids = game.GamePlayers.Select(gp => gp.PlayerId).ToList();
            var teamByPlayer = game.GamePlayers.ToDictionary(gp => gp.PlayerId, gp => gp.Team);
            var players = await db.Players.Where(p => ids.Contains(p.Id)).ToListAsync(ct);
            foreach (var p in players)
            {
                p.State = PlayerState.Waiting;
                p.GamesPlayed += 1;
                p.TotalPlaySeconds += elapsed;
                p.LastPlayedAt = now;
                p.WaitStartedAt = now;
                p.WaitAccumulatedSeconds = 0;

                if (r.WinningTeam is 1 or 2 && teamByPlayer.TryGetValue(p.Id, out var team))
                {
                    if (team == r.WinningTeam) p.Wins += 1;
                    else p.Losses += 1;
                }
            }

            game.WinningTeam = r.WinningTeam;

            court.Status = CourtStatus.Available;

            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }

        await events.BoardUpdatedAsync(r.SessionId, ct);
        await events.QueueUpdatedAsync(r.SessionId, ct);

        // Auto-advance: pull the recommended four onto the freed court.
        if (session.AutoAdvance)
        {
            var fresh = await db.Sessions
                .Include(s => s.Players).Include(s => s.Courts)
                .AsNoTracking().FirstAsync(s => s.Id == r.SessionId, ct);
            var ranked = fairness.Rank(
                fresh.Players.Where(p => p.State == PlayerState.Waiting),
                new FairnessWeights(fresh.WeightGames, fresh.WeightWait, fresh.WeightIdle), clock.UtcNow);
            var next = ranked.Take(4).Select(s => s.Player.Id).ToList();
            if (next.Count == 4)
                await mediator.Send(new AssignCourtCommand(r.SessionId, r.CourtId, next), ct);
        }

        return await mediator.Send(new GetQueueQuery(r.SessionId), ct);
    }
}
