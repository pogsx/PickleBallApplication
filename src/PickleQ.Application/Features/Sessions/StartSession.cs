using MediatR;
using Microsoft.EntityFrameworkCore;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;
using PickleQ.Domain.Enums;

namespace PickleQ.Application.Features.Sessions;

public record StartSessionCommand(Guid SessionId) : IRequest<Result>;

public class StartSessionHandler(IAppDbContext db, IClock clock) : IRequestHandler<StartSessionCommand, Result>
{
    public async Task<Result> Handle(StartSessionCommand r, CancellationToken ct)
    {
        var session = await db.Sessions.Include(s => s.Players)
            .FirstOrDefaultAsync(s => s.Id == r.SessionId, ct);
        if (session is null) return Result.Failure("Session not found.");
        if (session.Status == SessionStatus.Active) return Result.Failure("Session already active.");

        var now = clock.UtcNow;
        session.Status = SessionStatus.Active;
        session.StartedAt = now;

        foreach (var p in session.Players.Where(p => p.State == PlayerState.CheckedIn))
        {
            p.State = PlayerState.Waiting;
            p.WaitStartedAt = now;
            p.WaitAccumulatedSeconds = 0;
        }

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
