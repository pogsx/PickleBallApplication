using MediatR;
using Microsoft.EntityFrameworkCore;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;

namespace PickleQ.Application.Features.Sessions;

public record DeleteSessionCommand(Guid SessionId) : IRequest<Result>;

public class DeleteSessionHandler(IAppDbContext db) : IRequestHandler<DeleteSessionCommand, Result>
{
    public async Task<Result> Handle(DeleteSessionCommand r, CancellationToken ct)
    {
        var session = await db.Sessions
            .Include(s => s.Courts)
            .Include(s => s.Players)
            .Include(s => s.Games).ThenInclude(g => g.GamePlayers)
            .FirstOrDefaultAsync(s => s.Id == r.SessionId, ct);
        if (session is null) return Result.Failure("Session not found.");

        // Remove children in dependency order so it works on any provider,
        // regardless of cascade configuration.
        db.GamePlayers.RemoveRange(session.Games.SelectMany(g => g.GamePlayers));
        db.Games.RemoveRange(session.Games);
        db.Players.RemoveRange(session.Players);
        db.Courts.RemoveRange(session.Courts);
        db.Sessions.Remove(session);

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
