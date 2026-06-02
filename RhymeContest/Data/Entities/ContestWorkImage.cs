namespace RhymeContest.Data.Entities;

public class ContestWorkImage
{
    public int Id { get; set; }

    public int ContestWorkId { get; set; }

    public ContestWork ContestWork { get; set; } = default!;
    public string Url { get; set; } = "";
    public string? Caption { get; set; }

    public int SortOrder { get; set; }
}