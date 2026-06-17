using PickleQ.Domain.Common;
using PickleQ.Domain.Enums;

namespace PickleQ.Domain.Entities;

// A player checked in to a session. (In the production schema this splits into
// a persistent Member + a per-session SessionPlayer; folded here for clarity.)
public class Player : BaseEntity
{
    public Guid SessionId { get; set; }
    public Session? Session { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public SkillLevel Skill { get; set; } = SkillLevel.Intermediate;
    public string? ReClubMemberId { get; set; }
    public string? PhotoUrl { get; set; }

    public PlayerState State { get; set; } = PlayerState.CheckedIn;

    public int GamesPlayed { get; set; }
    public int Wins { get; set; }
    public int Losses { get; set; }
    public int TotalPlaySeconds { get; set; }

    public DateTimeOffset JoinedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? LastPlayedAt { get; set; }

    // Wait-time engine: derived from timestamps so it survives restarts/pauses.
    public DateTimeOffset? WaitStartedAt { get; set; }
    public int WaitAccumulatedSeconds { get; set; }
}
