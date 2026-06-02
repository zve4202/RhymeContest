using Microsoft.EntityFrameworkCore;
using RhymeContest.Data;
using RhymeContest.Data.Entities;

namespace RhymeContest.Services;

public class ContestVotingService
{
    private readonly ApplicationDbContext _db;

    public ContestVotingService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task SubmitOrUpdateVoteAsync(
        int contestId,
        string voterId,
        List<VoteItemInput> items)
    {
        var contest = await _db.PoetryContests
            .Include(x => x.VoteOptions)
            .FirstOrDefaultAsync(x => x.Id == contestId);

        if (contest == null)
            throw new InvalidOperationException("Конкурс не найден.");

        if (contest.Status != PoetryContestStatus.Voting)
            throw new InvalidOperationException("Голосование сейчас закрыто.");

        if (DateTime.UtcNow > contest.VotingEndsAtUtc)
            throw new InvalidOperationException("Время голосования истекло.");

        if (!contest.AllowModeratorVoting && contest.ModeratorId == voterId)
            throw new InvalidOperationException("Ведущий не участвует в голосовании.");

        await ValidateVoteAsync(contest, items);

        var vote = await _db.ContestVotes
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x =>
                x.PoetryContestId == contestId &&
                x.VoterId == voterId);

        if (vote == null)
        {
            vote = new ContestVote
            {
                PoetryContestId = contestId,
                VoterId = voterId,
                CreatedAtUtc = DateTime.UtcNow
            };

            _db.ContestVotes.Add(vote);
        }
        else
        {
            vote.UpdatedAtUtc = DateTime.UtcNow;
            _db.ContestVoteItems.RemoveRange(vote.Items);
        }

        var works = await _db.ContestWorks
            .Where(x => x.PoetryContestId == contestId)
            .Select(x => new { x.Id, x.AuthorId })
            .ToListAsync();

        foreach (var item in items)
        {
            var work = works.First(x => x.Id == item.ContestWorkId);

            vote.Items.Add(new ContestVoteItem
            {
                ContestWorkId = item.ContestWorkId,
                Value = item.Value,
                IsMaskedSelfVote = work.AuthorId == voterId
            });
        }

        await _db.SaveChangesAsync();
    }

    public async Task<Dictionary<int, int>> GetUserVoteValuesAsync(int contestId, string voterId)
    {
        var vote = await _db.ContestVotes
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x =>
                x.PoetryContestId == contestId &&
                x.VoterId == voterId);

        if (vote == null)
            return new Dictionary<int, int>();

        return vote.Items.ToDictionary(x => x.ContestWorkId, x => x.Value);
    }

    private async Task ValidateVoteAsync(
        PoetryContest contest,
        List<VoteItemInput> voteItems)
    {
        var options = await _db.ContestVoteOptions
            .Where(x => x.PoetryContestId == contest.Id)
            .ToListAsync();

        if (!options.Any())
            throw new InvalidOperationException("Для конкурса не настроены правила голосования.");

        var publishedWorkIds = await _db.ContestWorks
            .Where(x =>
                x.PoetryContestId == contest.Id &&
                x.Status == ContestWorkStatus.Published &&
                x.IsPublished)
            .Select(x => x.Id)
            .ToListAsync();

        foreach (var item in voteItems)
        {
            if (!publishedWorkIds.Contains(item.ContestWorkId))
                throw new InvalidOperationException("Нельзя голосовать за работу, не выставленную в конкурс.");

            if (!options.Any(x => x.Value == item.Value))
                throw new InvalidOperationException($"Оценка {item.Value} отсутствует в правилах конкурса.");
        }

        if (voteItems.GroupBy(x => x.ContestWorkId).Any(x => x.Count() > 1))
            throw new InvalidOperationException("Одной работе нельзя поставить несколько оценок.");

        foreach (var option in options.Where(x => x.MaxUsesPerVote.HasValue))
        {
            var usedCount = voteItems.Count(x => x.Value == option.Value);

            if (usedCount > option.MaxUsesPerVote!.Value)
            {
                throw new InvalidOperationException(
                    $"Оценку {option.Value} можно использовать не более {option.MaxUsesPerVote.Value} раз.");
            }
        }
    }
}