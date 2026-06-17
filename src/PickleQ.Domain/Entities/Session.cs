using PickleQ.Domain.Common;
using PickleQ.Domain.Enums;

namespace PickleQ.Domain.Entities;

public class Session : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public int NumCourts { get; set; }
    public int MaxPlayers { get; set; } = 150;
    public int GameDurationSeconds { get; set; } = 660;   // 11 minutes
    public int YellowWarnSeconds { get; set; } = 90;

    // Fairness weights (see FairnessService)
    public double WeightGames { get; set; } = 0.5;
    public double WeightWait { get; set; } = 0.4;
    public double WeightIdle { get; set; } = 0.1;

    public bool BalancedMode { get; set; } = true;
    public bool AutoAdvance { get; set; }

    public SessionStatus Status { get; set; } = SessionStatus.Upcoming;
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<Court> Courts { get; set; } = new();
    public List<Player> Players { get; set; } = new();
    public List<Game> Games { get; set; } = new();
}
