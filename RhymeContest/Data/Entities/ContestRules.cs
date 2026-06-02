// Data/Entities/ContestRules.cs
namespace RhymeContest.Data.Entities
{
    public sealed class ContestRules
    {
        public int MaxEntriesPerAuthor { get; set; } = 1;
        public bool OnlyNewWorks { get; set; } = true;
        public bool AllowOutOfCompetition { get; set; } = true;
        public bool AuthorMustVote { get; set; } = true;
        public bool HostCanVote { get; set; } = false;
        public int MinVoteValue { get; set; } = 0;
        public int MaxVoteValue { get; set; } = 3;
        public int BonusVoteValue { get; set; } = 4;
        public int MaxBonusVotesPerVoter { get; set; } = 1;
        public int TotalVotesLimit { get; set; }
    }
}
