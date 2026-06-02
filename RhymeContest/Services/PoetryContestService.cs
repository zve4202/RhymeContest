// PoetryContestService
using Microsoft.EntityFrameworkCore;
using RhymeContest.Data;
using RhymeContest.Data.Entities;

namespace RhymeContest.Services;

public class PoetryContestService
{
    private readonly ApplicationDbContext _db;
    public PoetryContestService(ApplicationDbContext db)
    {
        _db = db;
    }
    public async Task<PoetryContest> CreateContestAsync(
    string moderatorId,
    string title,
    string? description,
    DateTime submissionEndsAtUtc,
    DateTime votingEndsAtUtc,
    int totalVotesPerVoter)
    {
        if (string.IsNullOrWhiteSpace(moderatorId))
            throw new ArgumentException("Не указан ведущий конкурса.", nameof(moderatorId));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Название конкурса не может быть пустым.", nameof(title));

        if (submissionEndsAtUtc <= DateTime.UtcNow)
            throw new InvalidOperationException("Дата окончания приёма работ должна быть в будущем.");

        if (votingEndsAtUtc <= submissionEndsAtUtc)
            throw new InvalidOperationException("Дата окончания голосования должна быть позже окончания приёма работ.");

        if (totalVotesPerVoter <= 0)
            throw new InvalidOperationException("Количество голосов на участника должно быть больше нуля.");

        var contestNumber = await _db.PoetryContests.AnyAsync()
            ? await _db.PoetryContests.MaxAsync(x => x.ContestNumber) + 1
            : 1;

        var contest = new PoetryContest
        {
            ModeratorId = moderatorId,
            ContestNumber = contestNumber,
            Title = title.Trim(),
            Description = description?.Trim(),
            Status = PoetryContestStatus.Draft,

            BeginAtUtc = DateTime.UtcNow,
            SubmissionEndsAtUtc = submissionEndsAtUtc,
            VotingBeginsAtUtc = submissionEndsAtUtc,
            VotingEndsAtUtc = votingEndsAtUtc,

            MaxWorksPerAuthor = 1,
            RequireAuthorVoting = true,
            AllowOutOfCompetitionWorks = true,
            AllowModeratorVoting = false,

            MinVoteValue = 0,
            MaxVoteValue = 3,
            SpecialVoteValue = 4,
            MaxSpecialVotesPerVoter = 1,
            TotalVotesPerVoter = totalVotesPerVoter,

            IsArchived = false,
            ArchivedAtUtc = null
        };

        contest.VoteOptions.Add(new ContestVoteOption
        {
            Value = 5,
            Title = "Очень понравилось",
            MaxUsesPerVote = 1,
            IsDefaultForRest = false,
            SortOrder = 1
        });

        contest.VoteOptions.Add(new ContestVoteOption
        {
            Value = 4,
            Title = "Понравилось",
            MaxUsesPerVote = 2,
            IsDefaultForRest = false,
            SortOrder = 2
        });

        contest.VoteOptions.Add(new ContestVoteOption
        {
            Value = 3,
            Title = "Ну так, читабельно",
            MaxUsesPerVote = null,
            IsDefaultForRest = true,
            SortOrder = 3
        });

        contest.VoteOptions.Add(new ContestVoteOption
        {
            Value = 2,
            Title = "Не понравилось",
            MaxUsesPerVote = 2,
            IsDefaultForRest = false,
            SortOrder = 4
        });

        contest.VoteOptions.Add(new ContestVoteOption
        {
            Value = 1,
            Title = "Полный трэш",
            MaxUsesPerVote = 1,
            IsDefaultForRest = false,
            SortOrder = 5
        });

        _db.PoetryContests.Add(contest);
        await _db.SaveChangesAsync();

        return contest;
    }
    public async Task OpenContestAsync(int contestId)
    {
        var contest = await GetRequiredContestAsync(contestId);

        if (contest.Status != PoetryContestStatus.Draft)
            throw new InvalidOperationException("Открыть можно только конкурс в статусе Draft.");

        contest.Status = PoetryContestStatus.Opened;
        contest.BeginAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }
    public async Task StartAcceptingWorksAsync(int contestId)
    {
        var contest = await GetRequiredContestAsync(contestId);

        if (contest.Status != PoetryContestStatus.Opened)
            throw new InvalidOperationException("Начать приём работ можно только у открытого конкурса.");

        contest.Status = PoetryContestStatus.AcceptingWorks;

        await _db.SaveChangesAsync();
    }
    public async Task CloseSubmissionsAsync(int contestId)
    {
        var contest = await GetRequiredContestAsync(contestId);

        if (contest.Status != PoetryContestStatus.AcceptingWorks)
            throw new InvalidOperationException("Закрыть приём работ можно только во время приёма работ.");

        contest.Status = PoetryContestStatus.Voting;
        contest.VotingBeginsAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }
    public async Task CloseVotingAsync(int contestId)
    {
        var contest = await GetRequiredContestAsync(contestId);

        if (contest.Status != PoetryContestStatus.Voting)
            throw new InvalidOperationException("Закрыть голосование можно только у конкурса в статусе Voting.");

        contest.Status = PoetryContestStatus.Finished;

        await _db.SaveChangesAsync();
    }
    public async Task ArchiveContestAsync(int contestId)
    {
        var contest = await GetRequiredContestAsync(contestId);

        if (contest.Status != PoetryContestStatus.Finished)
            throw new InvalidOperationException("Архивировать можно только завершённый конкурс.");

        contest.Status = PoetryContestStatus.Archived;
        contest.IsArchived = true;
        contest.ArchivedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }
    public async Task<List<PoetryContest>> GetAllAsync()
    {
        return await _db.PoetryContests
            .Include(x => x.Moderator)
            .Include(x => x.Works)
            .OrderByDescending(x => x.BeginAtUtc)
            .ToListAsync();
    }
    public async Task<PoetryContest?> GetByIdAsync(int id)
    {
        return await _db.PoetryContests
            .Include(x => x.Moderator)
            .Include(x => x.Topics)
                .ThenInclude(x => x.ContestTopicType)
            .Include(x => x.Works)
                .ThenInclude(x => x.Author)
            .Include(x => x.Works)
                .ThenInclude(x => x.Images)
            .Include(x => x.Votes)
                .ThenInclude(x => x.Items)
            .Include(x => x.Reviews)
            .Include(x => x.PublicationPosts)
            .Include(x => x.VoteOptions)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
    private async Task<PoetryContest> GetRequiredContestAsync(int contestId)
    {
        var contest = await _db.PoetryContests
            .FirstOrDefaultAsync(x => x.Id == contestId);

        if (contest == null)
            throw new InvalidOperationException("Конкурс не найден.");

        return contest;
    }


}