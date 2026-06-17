using PickleQ.Domain.Entities;

namespace PickleQ.Application.Features.Courts;

public static class TeamBalancer
{
    // Returns (teamA, teamB). Balanced mode pairs strongest with weakest to even the sides.
    public static (List<Guid> A, List<Guid> B) Split(IReadOnlyList<Player> four, bool balanced)
    {
        if (balanced)
        {
            var s = four.OrderByDescending(p => p.Skill).ToList();
            return (new List<Guid> { s[0].Id, s[3].Id }, new List<Guid> { s[1].Id, s[2].Id });
        }
        return (new List<Guid> { four[0].Id, four[1].Id }, new List<Guid> { four[2].Id, four[3].Id });
    }
}
