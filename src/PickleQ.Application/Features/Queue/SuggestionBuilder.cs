using PickleQ.Application.Fairness;
using PickleQ.Domain.Entities;

namespace PickleQ.Application.Features.Queue;

public static class SuggestionBuilder
{
    // Walks the ranked queue and assigns the next 4 players to each available court.
    public static List<CourtSuggestionDto> Build(
        IReadOnlyList<ScoredPlayer> ranked,
        IEnumerable<Court> availableCourts)
    {
        var result = new List<CourtSuggestionDto>();
        var i = 0;
        foreach (var court in availableCourts.OrderBy(c => c.Number))
        {
            var four = ranked.Skip(i).Take(4).Select(s => s.Player.Id).ToList();
            if (four.Count == 4)
            {
                result.Add(new CourtSuggestionDto(court.Id, court.Label, four));
                i += 4;
            }
        }
        return result;
    }
}
