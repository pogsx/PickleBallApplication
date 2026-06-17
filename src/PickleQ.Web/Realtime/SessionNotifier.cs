using PickleQ.Application.Common.Interfaces;

namespace PickleQ.Web.Realtime;

// In-memory pub/sub so every connected circuit (organizer + any TV/board view)
// re-renders when session state changes. Implements the Application's publisher port,
// so the existing AssignCourt / EndGame handlers broadcast automatically.
public class SessionNotifier : ISessionEventPublisher
{
    public event Func<Guid, Task>? Changed;

    public Task BoardUpdatedAsync(Guid sessionId, CancellationToken ct = default) => BroadcastAsync(sessionId);
    public Task QueueUpdatedAsync(Guid sessionId, CancellationToken ct = default) => BroadcastAsync(sessionId);

    public async Task BroadcastAsync(Guid sessionId)
    {
        var handler = Changed;
        if (handler is null) return;
        foreach (var d in handler.GetInvocationList().Cast<Func<Guid, Task>>())
        {
            try { await d(sessionId); } catch { /* a dead circuit shouldn't break others */ }
        }
    }
}
