using PickleQ.Domain.Common;
using PickleQ.Domain.Enums;

namespace PickleQ.Domain.Entities;

public class Game : BaseEntity
{
    public Guid SessionId { get; set; }
    public Guid CourtId { get; set; }

    public GameStatus Status { get; set; } = GameStatus.InProgress;
    public int DurationSeconds { get; set; }

    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? PausedAt { get; set; }
    public int PausedTotalSeconds { get; set; }
    public DateTimeOffset? EndedAt { get; set; }
    public int? ElapsedSeconds { get; set; }
    public int? WinningTeam { get; set; } // 1, 2, or null (no result)

    public List<GamePlayer> GamePlayers { get; set; } = new();
}
