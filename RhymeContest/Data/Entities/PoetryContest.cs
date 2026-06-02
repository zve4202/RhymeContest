// Data/Entities/PoetryContest.cs
namespace RhymeContest.Data.Entities;

public class PoetryContest
{
    public int Id { get; set; }

    public int ContestNumber { get; set; }

    public string Title { get; set; } = "";
    public string? Description { get; set; }

    public string ModeratorId { get; set; } = "";
    public ApplicationUser Moderator { get; set; } = default!;
    public PoetryContestStatus Status { get; set; } = PoetryContestStatus.Draft;
    public DateTime BeginAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime SubmissionEndsAtUtc { get; set; }

    public DateTime VotingBeginsAtUtc { get; set; }

    public DateTime VotingEndsAtUtc { get; set; }

    public int MaxWorksPerAuthor { get; set; } = 1;
    public bool RequireAuthorVoting { get; set; } = true;
    public bool AllowOutOfCompetitionWorks { get; set; } = true;
    public bool AllowModeratorVoting { get; set; } = false;
    public int MinVoteValue { get; set; } = 0;
    public int MaxVoteValue { get; set; } = 3;
    public int SpecialVoteValue { get; set; } = 4;
    public int MaxSpecialVotesPerVoter { get; set; } = 1;
    public int TotalVotesPerVoter { get; set; }

    public bool IsArchived { get; set; }

    public DateTime? ArchivedAtUtc { get; set; }

    public ICollection<ContestTopic> Topics { get; set; } = new List<ContestTopic>();
    public ICollection<ContestWork> Works { get; set; } = new List<ContestWork>();
    public ICollection<ContestVote> Votes { get; set; } = new List<ContestVote>();
    public ICollection<ContestReview> Reviews { get; set; } = new List<ContestReview>();
    public ICollection<ContestPublicationPost> PublicationPosts { get; set; } = new List<ContestPublicationPost>();
    public ICollection<ContestVoteOption> VoteOptions { get; set; } = new List<ContestVoteOption>();
    
}