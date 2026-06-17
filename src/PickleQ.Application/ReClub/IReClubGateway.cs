using PickleQ.Domain.Enums;

namespace PickleQ.Application.ReClub;

// External player as represented in ReClub.
public record ReClubMember(string ExternalId, string Name, SkillLevel Skill, string? PhotoUrl, string? Phone);

// An upcoming ReClub event / open-play session and its registered players.
public record ReClubEvent(
    string ExternalId,
    string Name,
    DateTimeOffset StartsAt,
    string Venue,
    int CourtCount,
    IReadOnlyList<ReClubMember> Players);

// Port for ReClub. Implemented by a stub (default) and an HTTP adapter in Infrastructure.
// Swap implementations via the "ReClub:Mode" configuration key.
public interface IReClubGateway
{
    Task<IReadOnlyList<ReClubEvent>> GetUpcomingEventsAsync(CancellationToken ct = default);
    Task<ReClubEvent?> GetEventAsync(string externalId, CancellationToken ct = default);
}
