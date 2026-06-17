using MediatR;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;
using PickleQ.Application.ReClub;
using PickleQ.Domain.Entities;

namespace PickleQ.Application.Features.ReClub;

// Pulls a ReClub event and creates a local session (courts + players, with photos).
public record ImportReClubEventCommand(string ExternalId) : IRequest<Result<Guid>>;

public class ImportReClubEventHandler(IAppDbContext db, IReClubGateway gateway)
    : IRequestHandler<ImportReClubEventCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(ImportReClubEventCommand r, CancellationToken ct)
    {
        ReClubEvent? evt;
        try { evt = await gateway.GetEventAsync(r.ExternalId, ct); }
        catch (Exception ex) { return Result<Guid>.Failure($"Couldn't reach ReClub: {ex.Message}"); }
        if (evt is null) return Result<Guid>.Failure("ReClub event not found.");

        var session = new Session
        {
            Name = evt.Name,
            NumCourts = Math.Max(1, evt.CourtCount)
        };
        for (var i = 1; i <= session.NumCourts; i++)
            session.Courts.Add(new Court { SessionId = session.Id, Number = i, Label = $"Court {i}" });

        foreach (var m in evt.Players.Take(session.MaxPlayers))
        {
            session.Players.Add(new Player
            {
                SessionId = session.Id,
                Name = m.Name,
                Skill = m.Skill,
                Phone = m.Phone,
                PhotoUrl = m.PhotoUrl,
                ReClubMemberId = m.ExternalId
            });
        }

        db.Sessions.Add(session);
        await db.SaveChangesAsync(ct);
        return Result<Guid>.Success(session.Id);
    }
}
