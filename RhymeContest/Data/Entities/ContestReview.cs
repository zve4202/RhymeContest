// Data/Entities/ContestReview.cs
namespace RhymeContest.Data.Entities;

public class ContestReview
{
    public int Id { get; set; }

    public int PoetryContestId { get; set; }

    public PoetryContest PoetryContest { get; set; } = default!;
    public int? ContestWorkId { get; set; }

    public ContestWork? ContestWork { get; set; }

    public string AuthorId { get; set; } = "";
    public ApplicationUser Author { get; set; } = default!;
    public string Text { get; set; } = "";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}