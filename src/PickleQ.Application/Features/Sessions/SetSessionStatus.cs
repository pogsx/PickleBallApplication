using MediatR;
using Microsoft.EntityFrameworkCore;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;
using PickleQ.Domain.Enums;

namespace PickleQ.Application.Features.Sessions;

public enum SessionAction { Pause, Resume, End, Archive }

public record SetSessionStatusCommand(Guid SessionId, SessionAction Action) : IRequest<Result>;

public class SetSessionStatusHandler(IAppDbContext db, IClock clock) : IRequestHandler<SetSessionStatusCommand, Result>
{
    public async Task<Result> Handle(SetSessionStatusCommand r, CancellationToken ct)
    {
        var session = await db.Sessions
            .Include(s => s.Players)
            .Include(s => s.Games)
            .FirstOrDefaultAsync(s => s.Id == r.SessionId, ct);
        if (session is null) return Result.Failure("Session not found.");

        var now = clock.UtcNow;

        switch (r.Action)
        {
            case SessionAction.Pause:
                if (session.Status != SessionStatus.Active) return Result.Failure("Only an active session can be paused.");
                session.Status = SessionStatus.Paused;
                // Freeze wait clocks.
                foreach (var p in session.Players.Where(p => p.State == PlayerState.Waiting && p.WaitStartedAt is not null))
                {
                    p.WaitAccumulatedSeconds += (int)Math.Max(0, (now - p.WaitStartedAt!.Value).TotalSeconds);
                    p.WaitStartedAt = null;
                }
                // Freeze running game timers.
                foreach (var g in session.Games.Where(g => g.Status == GameStatus.InProgress && g.PausedAt is null))
                    g.PausedAt = now;
                break;

            case SessionAction.Resume:
                if (session.Status != SessionStatus.Paused) return Result.Failure("Only a paused session can be resumed.");
                session.Status = SessionStatus.Active;
                foreach (var p in session.Players.Where(p => p.State == PlayerState.Waiting))
                    p.WaitStartedAt = now;
                foreach (var g in session.Games.Where(g => g.Status == GameStatus.InProgress && g.PausedAt is not null))
                {
                    g.PausedTotalSeconds += (int)Math.Max(0, (now - g.PausedAt!.Value).TotalSeconds);
                    g.PausedAt = null;
                }
                break;

            case SessionAction.End:
                session.Status = SessionStatus.Completed;
                break;

            case SessionAction.Archive:
                session.Status = SessionStatus.Archived;
                break;
        }

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
