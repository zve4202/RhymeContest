// Data/Entities/ContestTopic.cs
namespace RhymeContest.Data.Entities;

public class ContestTopic
{
    public int Id { get; set; }

    public int PoetryContestId { get; set; }

    public PoetryContest PoetryContest { get; set; } = default!;

    public int ContestTopicTypeId { get; set; }

    public ContestTopicType ContestTopicType { get; set; } = default!;

    public string TopicText { get; set; } = "";

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public string? AuthorName { get; set; }

    public bool IsActive { get; set; } = true;

    public int SortOrder { get; set; }
}