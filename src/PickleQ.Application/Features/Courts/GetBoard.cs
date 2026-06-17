using MediatR;
using Microsoft.EntityFrameworkCore;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;
using PickleQ.Domain.Entities;
using PickleQ.Domain.Enums;

namespace PickleQ.Application.Features.Courts;

public record GetBoardQuery(Guid SessionId) : IRequest<Result<BoardDto>>;

public class GetBoardHandler(IAppDbContext db, IClock clock) : IRequestHandler<GetBoardQuery, Result<BoardDto>>
{
    public async Task<Result<BoardDto>> Handle(GetBoardQuery r, CancellationToken ct)
    {
        var session = await db.Sessions
            .Include(s => s.Courts)
            .Include(s => s.Players)
            .Include(s => s.Games).ThenInclude(g => g.GamePlayers)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == r.SessionId, ct);
        if (session is null) return Result<BoardDto>.Failure("Session not found.");

        var now = clock.UtcNow;
        var playersById = session.Players.ToDictionary(p => p.Id);

        BoardPlayerDto Map(Guid id) =>
            playersById.TryGetValue(id, out var p)
                ? new BoardPlayerDto(p.Id, p.Name, p.Skill, p.PhotoUrl)
                : new BoardPlayerDto(id, "?", SkillLevel.Intermediate, null);

        var courts = session.Courts.OrderBy(c => c.Number).Select(c =>
        {
            var game = session.Games.FirstOrDefault(g => g.CourtId == c.Id && g.Status != GameStatus.Completed && g.Status != GameStatus.Abandoned);
            BoardGameDto? gameDto = null;
            if (game is not null)
            {
                var elapsed = (int)Math.Max(0, ((game.PausedAt ?? now) - game.StartedAt).TotalSeconds) - game.PausedTotalSeconds;
                elapsed = Math.Max(0, elapsed);
                var remaining = game.DurationSeconds - elapsed;
                gameDto = new BoardGameDto(
                    game.Id, game.DurationSeconds, elapsed, remaining,
                    remaining < 0, game.PausedAt is not null,
                    game.GamePlayers.Where(gp => gp.Team == 1).Select(gp => Map(gp.PlayerId)).ToList(),
                    game.GamePlayers.Where(gp => gp.Team == 2).Select(gp => Map(gp.PlayerId)).ToList());
            }
            return new BoardCourtDto(c.Id, c.Number, c.Label, c.Status, gameDto);
        }).ToList();

        var overview = new OverviewDto(
            session.Players.Count(p => p.State != PlayerState.CheckedOut),
            session.Courts.Count,
            session.Courts.Count(c => c.Status == CourtStatus.Playing),
            session.Players.Count(p => p.State == PlayerState.Waiting),
            session.Games.Count(g => g.Status == GameStatus.Completed));

        var sessionElapsed = session.StartedAt is { } st ? (int)Math.Max(0, (now - st).TotalSeconds) : 0;

        return Result<BoardDto>.Success(new BoardDto(
            session.Id, session.Name, session.Status, sessionElapsed, overview, courts));
    }
}
