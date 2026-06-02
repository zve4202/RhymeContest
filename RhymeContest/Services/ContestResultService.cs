using Microsoft.EntityFrameworkCore;
using RhymeContest.Data;
using RhymeContest.Data.Entities;

namespace RhymeContest.Services;

public class ContestResultService
{
    private readonly ApplicationDbContext _db;

    public ContestResultService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<ContestResultItem>> CalculateResultsAsync(int contestId)
    {
        var works = await _db.ContestWorks
            .Where(x =>
                x.PoetryContestId == contestId &&
                x.Status == ContestWorkStatus.Published &&
                x.IsPublished)
            .OrderBy(x => x.Number)
            .ToListAsync();

        var voteItems = await _db.ContestVoteItems
            .Include(x => x.ContestWork)
            .Where(x =>
                x.ContestWork.PoetryContestId == contestId &&
                !x.IsMaskedSelfVote)
            .ToListAsync();

        var results = works
            .Select(work =>
            {
                var workVoteItems = voteItems
                    .Where(v => v.ContestWorkId == work.Id)
                    .ToList();

                return new ContestResultItem
                {
                    WorkId = work.Id,
                    WorkNumber = work.Number,
                    WorkTitle = work.Title,
                    TopicLine = work.TopicLine,
                    Score = workVoteItems.Sum(v => v.Value),
                    VotesCount = workVoteItems.Count
                };
            })
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.VotesCount)
            .ThenBy(x => x.WorkNumber)
            .ToList();

        var place = 1;

        for (var i = 0; i < results.Count; i++)
        {
            if (i > 0 && results[i].Score == results[i - 1].Score)
            {
                results[i].Place = results[i - 1].Place;
            }
            else
            {
                results[i].Place = place;
            }

            place++;
        }

        return results;
    }
}