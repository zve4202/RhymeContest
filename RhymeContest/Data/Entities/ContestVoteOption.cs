namespace RhymeContest.Data.Entities;

public class ContestVoteOption
{
    public int Id { get; set; }

    public int PoetryContestId { get; set; }
    public PoetryContest PoetryContest { get; set; } = default!;

    public int Value { get; set; }

    public string Title { get; set; } = "";

    public int? MaxUsesPerVote { get; set; }

    public bool IsDefaultForRest { get; set; }

    public int SortOrder { get; set; }
}