using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;
using PickleQ.Domain.Entities;
using PickleQ.Domain.Enums;

namespace PickleQ.Application.Features.Courts;

public record AssignCourtCommand(Guid SessionId, Guid CourtId, List<Guid> PlayerIds) : IRequest<Result<Guid>>;

public class AssignCourtValidator : AbstractValidator<AssignCourtCommand>
{
    public AssignCourtValidator()
    {
        RuleFor(x => x.PlayerIds).NotNull().Must(p => p.Count == 4).WithMessage("Exactly 4 players are required.");
        RuleFor(x => x.PlayerIds).Must(p => p.Distinct().Count() == p.Count).WithMessage("Players must be distinct.");
    }
}

public class AssignCourtHandler(IAppDbContext db, IClock clock, ISessionEventPublisher events)
    : IRequestHandler<AssignCourtCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(AssignCourtCommand r, CancellationToken ct)
    {
        var session = await db.Sessions.FirstOrDefaultAsync(s => s.Id == r.SessionId, ct);
        if (session is null) return Result<Guid>.Failure("Session not found.");

        // Atomic commit: re-validate state under a transaction so two courts can never
        // grab the same player (prevents double-booking — FR-5.4).
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var court = await db.Courts.FirstOrDefaultAsync(c => c.Id == r.CourtId && c.SessionId == r.SessionId, ct);
        if (court is null) return Result<Guid>.Failure("Court not found.");
        if (court.Status != CourtStatus.Available) return Result<Guid>.Failure("Court is not available.");

        var players = await db.Players
            .Where(p => r.PlayerIds.Contains(p.Id) && p.SessionId == r.SessionId)
            .ToListAsync(ct);

        if (players.Count != 4 || players.Any(p => p.State != PlayerState.Waiting))
            return Result<Guid>.Failure("One or more players are no longer waiting. Re-fetch the suggestion.");

        var now = clock.UtcNow;
        var (teamA, teamB) = TeamBalancer.Split(players, session.BalancedMode);

        foreach (var p in players)
        {
            p.State = PlayerState.Playing;
            p.WaitStartedAt = null;
            p.WaitAccumulatedSeconds = 0;
        }

        var game = new Game
        {
            SessionId = r.SessionId,
            CourtId = court.Id,
            Status = GameStatus.InProgress,
            DurationSeconds = session.GameDurationSeconds,
            StartedAt = now
        };
        foreach (var id in teamA) game.GamePlayers.Add(new GamePlayer { GameId = game.Id, PlayerId = id, Team = 1 });
        foreach (var id in teamB) game.GamePlayers.Add(new GamePlayer { GameId = game.Id, PlayerId = id, Team = 2 });
        db.Games.Add(game);

        court.Status = CourtStatus.Playing;

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        await events.BoardUpdatedAsync(r.SessionId, ct);
        await events.QueueUpdatedAsync(r.SessionId, ct);
        return Result<Guid>.Success(game.Id);
    }
}
