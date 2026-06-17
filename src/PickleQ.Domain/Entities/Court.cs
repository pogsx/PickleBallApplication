using PickleQ.Domain.Common;
using PickleQ.Domain.Enums;

namespace PickleQ.Domain.Entities;

public class Court : BaseEntity
{
    public Guid SessionId { get; set; }
    public Session? Session { get; set; }

    public int Number { get; set; }
    public string Label { get; set; } = string.Empty;
    public CourtStatus Status { get; set; } = CourtStatus.Available;
}
