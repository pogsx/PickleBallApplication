using MediatR;
using Microsoft.EntityFrameworkCore;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;
using PickleQ.Application.Fairness;
using PickleQ.Domain.Enums;

namespace PickleQ.Application.Features.Queue;

public record GetQueueQuery(Guid SessionId) : IRequest<Result<QueueDto>>;

public class GetQueueHandler(IAppDbContext db, IFairnessService fairness, IClock clock)
    : IRequestHandler<GetQueueQuery, Result<QueueDto>>
{
    public async Task<Result<QueueDto>> Handle(GetQueueQuery r, CancellationToken ct)
    {
        var session = await db.Sessions
            .Include(s => s.Players)
            .Include(s => s.Courts)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == r.SessionId, ct);
        if (session is null) return Result<QueueDto>.Failure("Session not found.");

        var waiting = session.Players.Where(p => p.State == PlayerState.Waiting);
        var ranked = fairness.Rank(waiting, new FairnessWeights(session.WeightGames, session.WeightWait, session.WeightIdle), clock.UtcNow);

        var entries = ranked.Select(s => new QueueEntryDto(
            s.Player.Id, s.Player.Name, s.Player.Skill, s.Player.PhotoUrl, s.Rank,
            s.WaitSeconds, s.Player.GamesPlayed, s.Score, s.GamesFactor, s.WaitFactor, s.IdleFactor)).ToList();

        var available = session.Courts.Where(c => c.Status == CourtStatus.Available);
        var suggestions = SuggestionBuilder.Build(ranked, available);

        return Result<QueueDto>.Success(new QueueDto(entries, suggestions));
    }
}
