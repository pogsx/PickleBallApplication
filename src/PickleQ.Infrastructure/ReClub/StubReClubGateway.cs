using PickleQ.Application.ReClub;
using PickleQ.Domain.Enums;

namespace PickleQ.Infrastructure.ReClub;

// Default offline implementation so the ReClub import UI is fully demonstrable
// without live API access. Replace with HttpReClubGateway once you have ReClub API
// credentials (set "ReClub:Mode": "Http" in configuration).
public class StubReClubGateway : IReClubGateway
{
    private static string Photo(string seed) => $"https://ui-avatars.com/api/?background=0d9488&color=fff&name={Uri.EscapeDataString(seed)}";

    private static readonly List<ReClubEvent> Events = new()
    {
        new ReClubEvent("evt-001", "Friday Night Social (ReClub)", DateTimeOffset.UtcNow.AddDays(1), "Dink & Drive Courts", 4, new[]
        {
            new ReClubMember("rc-01", "Maya Cruz", SkillLevel.Intermediate, Photo("Maya Cruz"), null),
            new ReClubMember("rc-02", "Dale Reyes", SkillLevel.Beginner, Photo("Dale Reyes"), null),
            new ReClubMember("rc-03", "John Lim", SkillLevel.Advanced, Photo("John Lim"), null),
            new ReClubMember("rc-04", "Ana Santos", SkillLevel.Intermediate, Photo("Ana Santos"), null),
            new ReClubMember("rc-05", "Lee Tan", SkillLevel.LowerIntermediate, Photo("Lee Tan"), null),
            new ReClubMember("rc-06", "Ramon Diaz", SkillLevel.Pro, Photo("Ramon Diaz"), null),
            new ReClubMember("rc-07", "Bea Ong", SkillLevel.LowerIntermediate, Photo("Bea Ong"), null),
            new ReClubMember("rc-08", "Carlo Yu", SkillLevel.Advanced, Photo("Carlo Yu"), null),
        }),
        new ReClubEvent("evt-002", "Sunday Round Robin (ReClub)", DateTimeOffset.UtcNow.AddDays(3), "Dink & Drive Courts", 6, new[]
        {
            new ReClubMember("rc-11", "Ivy Go", SkillLevel.Intermediate, Photo("Ivy Go"), null),
            new ReClubMember("rc-12", "Paolo Sy", SkillLevel.Beginner, Photo("Paolo Sy"), null),
            new ReClubMember("rc-13", "Nina Roxas", SkillLevel.Intermediate, Photo("Nina Roxas"), null),
            new ReClubMember("rc-14", "Edu Lim", SkillLevel.Advanced, Photo("Edu Lim"), null),
        }),
    };

    public Task<IReadOnlyList<ReClubEvent>> GetUpcomingEventsAsync(CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<ReClubEvent>>(Events);

    public Task<ReClubEvent?> GetEventAsync(string externalId, CancellationToken ct = default)
        => Task.FromResult(Events.FirstOrDefault(e => e.ExternalId == externalId));
}
