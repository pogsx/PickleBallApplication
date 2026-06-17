using MediatR;
using Microsoft.EntityFrameworkCore;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;
using PickleQ.Domain.Enums;

namespace PickleQ.Application.Features.Stats;

public record PlayerStatDto(
    Guid PlayerId,
    string Name,
    SkillLevel Skill,
    string? PhotoUrl,
    int GamesPlayed,
    int Wins,
    int Losses,
    int TotalPlaySeconds);

public record GetSessionStatsQuery(Guid SessionId) : IRequest<Result<List<PlayerStatDto>>>;

public class GetSessionStatsHandler(IAppDbContext db) : IRequestHandler<GetSessionStatsQuery, Result<List<PlayerStatDto>>>
{
    public async Task<Result<List<PlayerStatDto>>> Handle(GetSessionStatsQuery r, CancellationToken ct)
    {
        var session = await db.Sessions.FirstOrDefaultAsync(s => s.Id == r.SessionId, ct);
        if (session is null) return Result<List<PlayerStatDto>>.Failure("Session not found.");

        var stats = await db.Players
            .Where(p => p.SessionId == r.SessionId && p.State != PlayerState.CheckedOut)
            .OrderByDescending(p => p.Wins)
            .ThenBy(p => p.Losses)
            .ThenBy(p => p.Name)
            .Select(p => new PlayerStatDto(
                p.Id, p.Name, p.Skill, p.PhotoUrl,
                p.GamesPlayed, p.Wins, p.Losses, p.TotalPlaySeconds))
            .ToListAsync(ct);

        return Result<List<PlayerStatDto>>.Success(stats);
    }
}
