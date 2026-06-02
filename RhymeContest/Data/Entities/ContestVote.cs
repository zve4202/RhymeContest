namespace RhymeContest.Data.Entities;

public class ContestVote
{
    public int Id { get; set; }

    public int PoetryContestId { get; set; }

    public PoetryContest PoetryContest { get; set; } = default!;
    public string VoterId { get; set; } = "";
    public ApplicationUser Voter { get; set; } = default!;
    public string? DelegatedByAuthorId { get; set; }

    public ApplicationUser? DelegatedByAuthor { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAtUtc { get; set; }

    public ICollection<ContestVoteItem> Items { get; set; } = new List<ContestVoteItem>();
}