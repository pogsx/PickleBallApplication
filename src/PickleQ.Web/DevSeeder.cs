using Microsoft.EntityFrameworkCore;
using PickleQ.Domain.Entities;
using PickleQ.Domain.Enums;
using PickleQ.Infrastructure.Persistence;

namespace PickleQ.Web;

public static class DevSeeder
{
    private static readonly (string Name, SkillLevel Skill)[] Roster =
    {
        ("Maya Cruz", SkillLevel.Intermediate), ("Dale Reyes", SkillLevel.Beginner),
        ("John Lim", SkillLevel.Advanced), ("Ana Santos", SkillLevel.Intermediate),
        ("Lee Tan", SkillLevel.LowerIntermediate), ("Ramon Diaz", SkillLevel.Pro),
        ("Bea Ong", SkillLevel.LowerIntermediate), ("Carlo Yu", SkillLevel.Advanced),
        ("Ivy Go", SkillLevel.Intermediate), ("Paolo Sy", SkillLevel.Beginner),
        ("Nina Roxas", SkillLevel.Intermediate), ("Edu Lim", SkillLevel.Advanced),
    };

    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Sessions.AnyAsync()) return;

        var session = new Session { Name = "Friday Open Play", NumCourts = 4 };
        for (var i = 1; i <= session.NumCourts; i++)
            session.Courts.Add(new Court { SessionId = session.Id, Number = i, Label = $"Court {i}" });
        foreach (var (name, skill) in Roster)
            session.Players.Add(new Player { SessionId = session.Id, Name = name, Skill = skill, State = PlayerState.CheckedIn });

        db.Sessions.Add(session);
        await db.SaveChangesAsync();
    }
}
