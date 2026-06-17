using PickleQ.Domain.Enums;

namespace PickleQ.Application.Features.Courts;

public record BoardPlayerDto(Guid PlayerId, string Name, SkillLevel Skill, string? PhotoUrl);

public record BoardGameDto(
    Guid GameId,
    int DurationSeconds,
    int ElapsedSeconds,
    int RemainingSeconds,
    bool IsOvertime,
    bool IsPaused,
    List<BoardPlayerDto> TeamA,
    List<BoardPlayerDto> TeamB);

public record BoardCourtDto(Guid CourtId, int Number, string Label, CourtStatus Status, BoardGameDto? Game);

public record OverviewDto(
    int TotalPlayers, int TotalCourts, int ActiveCourts, int WaitingPlayers, int CompletedGames);

public record BoardDto(
    Guid SessionId, string Name, SessionStatus Status, int ElapsedSeconds,
    OverviewDto Overview, List<BoardCourtDto> Courts);
