namespace PickleQ.Domain.Enums;

public enum SkillLevel
{
    Beginner = 1,
    LowerIntermediate = 2,
    Intermediate = 3,
    Advanced = 4,
    Pro = 5
}

public enum SessionStatus
{
    Upcoming = 0,
    Active = 1,
    Paused = 2,
    Completed = 3,
    Archived = 4
}

public enum CourtStatus
{
    Available = 0,
    Playing = 1,
    Disabled = 2
}

public enum PlayerState
{
    CheckedIn = 0,
    Waiting = 1,
    Playing = 2,
    CheckedOut = 3
}

public enum GameStatus
{
    InProgress = 0,
    Paused = 1,
    Completed = 2,
    Abandoned = 3
}
