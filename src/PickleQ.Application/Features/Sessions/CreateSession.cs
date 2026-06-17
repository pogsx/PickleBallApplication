using FluentValidation;
using MediatR;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;
using PickleQ.Domain.Entities;

namespace PickleQ.Application.Features.Sessions;

public record CreateSessionCommand(
    string Name,
    int NumCourts,
    int GameDurationSeconds = 660,
    int YellowWarnSeconds = 90,
    double WeightGames = 0.5,
    double WeightWait = 0.4,
    double WeightIdle = 0.1,
    bool BalancedMode = true,
    bool AutoAdvance = false) : IRequest<Result<Guid>>;

public class CreateSessionValidator : AbstractValidator<CreateSessionCommand>
{
    public CreateSessionValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.NumCourts).InclusiveBetween(1, 40);
        RuleFor(x => x.GameDurationSeconds).InclusiveBetween(60, 3600);
    }
}

public class CreateSessionHandler(IAppDbContext db) : IRequestHandler<CreateSessionCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateSessionCommand r, CancellationToken ct)
    {
        // Fall back to sensible defaults if no weights were supplied.
        var (wg, ww, wi) = (r.WeightGames + r.WeightWait + r.WeightIdle) <= 0
            ? (0.5, 0.4, 0.1)
            : (r.WeightGames, r.WeightWait, r.WeightIdle);

        var session = new Session
        {
            Name = r.Name,
            NumCourts = r.NumCourts,
            GameDurationSeconds = r.GameDurationSeconds,
            YellowWarnSeconds = r.YellowWarnSeconds,
            WeightGames = wg,
            WeightWait = ww,
            WeightIdle = wi,
            BalancedMode = r.BalancedMode,
            AutoAdvance = r.AutoAdvance
        };

        for (var i = 1; i <= r.NumCourts; i++)
            session.Courts.Add(new Court { SessionId = session.Id, Number = i, Label = $"Court {i}" });

        db.Sessions.Add(session);
        await db.SaveChangesAsync(ct);
        return Result<Guid>.Success(session.Id);
    }
}
