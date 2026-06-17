using MediatR;
using Microsoft.EntityFrameworkCore;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;
using PickleQ.Domain.Enums;

namespace PickleQ.Application.Features.Sessions;

public record SessionSummaryDto(Guid Id, string Name, SessionStatus Status, int NumCourts);

public record ListSessionsQuery : IRequest<Result<List<SessionSummaryDto>>>;

public class ListSessionsHandler(IAppDbContext db) : IRequestHandler<ListSessionsQuery, Result<List<SessionSummaryDto>>>
{
    public async Task<Result<List<SessionSummaryDto>>> Handle(ListSessionsQuery r, CancellationToken ct)
    {
        var list = await db.Sessions.AsNoTracking()
            .OrderByDescending(s => s.CreatedAt)
            .Select(s => new SessionSummaryDto(s.Id, s.Name, s.Status, s.NumCourts))
            .ToListAsync(ct);
        return Result<List<SessionSummaryDto>>.Success(list);
    }
}
