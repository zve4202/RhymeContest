namespace RhymeContest.Services;

public class ContestResultItem
{
    public int Place { get; set; }

    public int WorkId { get; set; }

    public int WorkNumber { get; set; }

    public string WorkTitle { get; set; } = "";

    public string TopicLine { get; set; } = "";

    public int Score { get; set; }

    public int VotesCount { get; set; }
}