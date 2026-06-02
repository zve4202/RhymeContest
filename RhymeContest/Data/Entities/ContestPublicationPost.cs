// Data/Entities/ContestPublicationPost.cs
namespace RhymeContest.Data.Entities;

public class ContestPublicationPost
{
    public int Id { get; set; }

    public int PoetryContestId { get; set; }

    public PoetryContest PoetryContest { get; set; } = default!;
    public int ContestWorkId { get; set; }

    public ContestWork ContestWork { get; set; } = default!;
    public int PostNumber { get; set; }

    public string Content { get; set; } = "";
    public bool IsOverflowPost { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}