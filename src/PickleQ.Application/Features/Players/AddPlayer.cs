using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PickleQ.Application.Common.Interfaces;
using PickleQ.Application.Common.Models;
using PickleQ.Domain.Entities;
using PickleQ.Domain.Enums;

namespace PickleQ.Application.Features.Players;

public record AddPlayerCommand(
    Guid SessionId,
    string Name,
    SkillLevel Skill = SkillLevel.Intermediate,
    string? Phone = null,
    string? ReClubMemberId = null) : IRequest<Result<Guid>>;

public class AddPlayerValidator : AbstractValidator<AddPlayerCommand>
{
    public AddPlayerValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.SessionId).NotEmpty();
    }
}

public class AddPlayerHandler(IAppDbContext db, IClock clock) : IRequestHandler<AddPlayerCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(AddPlayerCommand r, CancellationToken ct)
    {
        var session = await db.Sessions.FirstOrDefaultAsync(s => s.Id == r.SessionId, ct);
        if (session is null) return Result<Guid>.Failure("Session not found.");

        var count = await db.Players.CountAsync(p => p.SessionId == r.SessionId && p.State != PlayerState.CheckedOut, ct);
        if (count >= session.MaxPlayers) return Result<Guid>.Failure("Session is at maximum capacity.");

        var now = clock.UtcNow;
        var active = session.Status == SessionStatus.Active;
        var player = new Player
        {
            SessionId = r.SessionId,
            Name = r.Name,
            Skill = r.Skill,
            Phone = r.Phone,
            ReClubMemberId = r.ReClubMemberId,
            JoinedAt = now,
            State = active ? PlayerState.Waiting : PlayerState.CheckedIn,
            WaitStartedAt = active ? now : null
        };

        db.Players.Add(player);
        await db.SaveChangesAsync(ct);
        return Result<Guid>.Success(player.Id);
    }
}
