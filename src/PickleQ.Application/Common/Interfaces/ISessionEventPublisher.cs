namespace PickleQ.Application.Common.Interfaces;

// Implemented in the API layer over SignalR. Keeps Application free of transport concerns.
public interface ISessionEventPublisher
{
    Task BoardUpdatedAsync(Guid sessionId, CancellationToken ct = default);
    Task QueueUpdatedAsync(Guid sessionId, CancellationToken ct = default);
}
