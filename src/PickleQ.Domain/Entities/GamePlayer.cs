using PickleQ.Domain.Common;

namespace PickleQ.Domain.Entities;

public class GamePlayer : BaseEntity
{
    public Guid GameId { get; set; }
    public Game? Game { get; set; }

    public Guid PlayerId { get; set; }
    public Player? Player { get; set; }

    public int Team { get; set; } // 1 or 2
}
