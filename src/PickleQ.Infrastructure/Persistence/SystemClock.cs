using PickleQ.Application.Common.Interfaces;

namespace PickleQ.Infrastructure.Persistence;

public class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
