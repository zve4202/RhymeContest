namespace RhymeContest.Data.Entities;

public class ContestVoteItem
{
    public int Id { get; set; }

    public int ContestVoteId { get; set; }

    public ContestVote ContestVote { get; set; } = default!;
    public int ContestWorkId { get; set; }

    public ContestWork ContestWork { get; set; } = default!;
    public int Value { get; set; }

    public bool IsMaskedSelfVote { get; set; }
}