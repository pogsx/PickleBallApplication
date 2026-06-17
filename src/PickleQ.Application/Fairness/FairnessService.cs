using PickleQ.Domain.Entities;

namespace PickleQ.Application.Fairness;

public record FairnessWeights(double Games, double Wait, double Idle);

public record ScoredPlayer(
    Player Player,
    int WaitSeconds,
    int IdleSeconds,
    double GamesFactor,
    double WaitFactor,
    double IdleFactor,
    double Score)
{
    public int Rank { get; set; }
}

public interface IFairnessService
{
    // Ranks the waiting players highest-priority first.
    IReadOnlyList<ScoredPlayer> Rank(
        IEnumerable<Player> waiting,
        FairnessWeights weights,
        DateTimeOffset now);
}

/// <summary>
/// Normalized, weighted fairness scoring.
///   gamesFactor = (gMax - g) / gMax        (fewer games  => higher)
///   waitFactor  = wait / wMax              (longer wait  => higher)
///   idleFactor  = idle / idleMax           (longer idle  => higher)
///   score = Wg*gamesFactor + Ww*waitFactor + Wi*idleFactor
/// Ties broken first-come-first-served on the current wait start, then join order.
/// </summary>
public class FairnessService : IFairnessService
{
    public IReadOnlyList<ScoredPlayer> Rank(
        IEnumerable<Player> waiting,
        FairnessWeights weights,
        DateTimeOffset now)
    {
        var list = waiting.ToList();
        if (list.Count == 0) return Array.Empty<ScoredPlayer>();

        int WaitOf(Player p) =>
            p.WaitAccumulatedSeconds +
            (p.WaitStartedAt is { } ws ? (int)Math.Max(0, (now - ws).TotalSeconds) : 0);

        int IdleOf(Player p) =>
            (int)Math.Max(0, (now - (p.LastPlayedAt ?? p.JoinedAt)).TotalSeconds);

        var gMax = Math.Max(1, list.Max(p => p.GamesPlayed));
        var waits = list.ToDictionary(p => p.Id, WaitOf);
        var idles = list.ToDictionary(p => p.Id, IdleOf);
        var wMax = Math.Max(1, waits.Values.Max());
        var iMax = Math.Max(1, idles.Values.Max());

        var scored = list.Select(p =>
        {
            var gf = (gMax - p.GamesPlayed) / (double)gMax;
            var wf = waits[p.Id] / (double)wMax;
            var idf = idles[p.Id] / (double)iMax;
            var score = weights.Games * gf + weights.Wait * wf + weights.Idle * idf;
            return new ScoredPlayer(p, waits[p.Id], idles[p.Id], gf, wf, idf, score);
        })
        .OrderByDescending(s => s.Score)
        .ThenBy(s => s.Player.WaitStartedAt ?? DateTimeOffset.MaxValue) // FCFS
        .ThenBy(s => s.Player.JoinedAt)
        .ToList();

        for (var i = 0; i < scored.Count; i++) scored[i].Rank = i + 1;
        return scored;
    }
}
