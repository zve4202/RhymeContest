// Data/Entities/PoetryContestStatus.cs
namespace RhymeContest.Data.Entities;

public enum PoetryContestStatus
{
    Draft = 0,
    Opened = 1,
    AcceptingWorks = 2,
    Voting = 3,
    Finished = 4,
    Archived = 5
}