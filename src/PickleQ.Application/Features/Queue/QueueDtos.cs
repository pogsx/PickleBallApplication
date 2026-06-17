using PickleQ.Domain.Enums;

namespace PickleQ.Application.Features.Queue;

public record QueueEntryDto(
    Guid PlayerId,
    string Name,
    SkillLevel Skill,
    string? PhotoUrl,
    int Rank,
    int WaitSeconds,
    int GamesPlayed,
    double Score,
    double GamesFactor,
    double WaitFactor,
    double IdleFactor);

public record CourtSuggestionDto(Guid CourtId, string Label, List<Guid> PlayerIds);

public record QueueDto(List<QueueEntryDto> Queue, List<CourtSuggestionDto> Suggestions);
