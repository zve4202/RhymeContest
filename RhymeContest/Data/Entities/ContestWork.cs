// Data/Entities/ContestWork.cs
using RhymeContest.Services;

namespace RhymeContest.Data.Entities;

public class ContestWork
{
    public int Id { get; set; }

    public int PoetryContestId { get; set; }

    public PoetryContest PoetryContest { get; set; } = default!;
    public string AuthorId { get; set; } = "";
    public ApplicationUser Author { get; set; } = default!;
    public int Number { get; set; }

    public string Title { get; set; } = "";
    public string TopicLine { get; set; } = "";
    public string Text { get; set; } = "";
    public bool IsAnonymous { get; set; } = true;
    public bool IsOutOfCompetition { get; set; }

    public bool IsPublished { get; set; }

    public bool IsNewWorkConfirmed { get; set; }

    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAtUtc { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime? ModeratedAtUtc { get; set; }
    public string? ModeratedById { get; set; }
    public ContestWorkStatus Status { get; set; } = ContestWorkStatus.PendingModeration;
    public ICollection<ContestWorkImage> Images { get; set; } = new List<ContestWorkImage>();
    public ICollection<ContestVoteItem> VoteItems { get; set; } = new List<ContestVoteItem>();

}