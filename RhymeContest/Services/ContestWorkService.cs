using Microsoft.EntityFrameworkCore;
using RhymeContest.Data;
using RhymeContest.Data.Entities;

namespace RhymeContest.Services;

public partial class ContestWorkService
{
    private readonly ApplicationDbContext _db;
    public ContestWorkService(ApplicationDbContext db)
    {
        _db = db;
    }
    public async Task<ContestWork> SubmitWorkAsync(int contestId, string authorId, int topicId, string title, string text)
    {
        var contest = await _db.PoetryContests
            .Include(x => x.Works)
            .FirstOrDefaultAsync(x => x.Id == contestId);

        if (contest == null)
            throw new InvalidOperationException("Конкурс не найден.");

        if (contest.Status != PoetryContestStatus.AcceptingWorks)
            throw new InvalidOperationException("Приём работ сейчас закрыт.");

        var authorWorksCount = await _db.ContestWorks.CountAsync(x =>
            x.PoetryContestId == contestId &&
            x.AuthorId == authorId &&
            !x.IsOutOfCompetition);

        if (authorWorksCount >= contest.MaxWorksPerAuthor)
            throw new InvalidOperationException("Вы уже отправили максимальное количество работ на этот конкурс.");

        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidOperationException("Название работы не может быть пустым.");

        if (string.IsNullOrWhiteSpace(text))
            throw new InvalidOperationException("Текст работы не может быть пустым.");

        var topic = await _db.ContestTopics.FirstOrDefaultAsync(x => x.Id == topicId);

        if (topic == null)
            throw new InvalidOperationException("Тема конкурса не найдена.");

        var work = new ContestWork
        {
            PoetryContestId = contestId,
            AuthorId = authorId,
            Title = title.Trim(),
            TopicLine = topic.TopicText,
            Text = text.Trim(),
            Status = ContestWorkStatus.PendingModeration,
            IsPublished = false,
            IsAnonymous = true,
            IsNewWorkConfirmed = true,
            SubmittedAtUtc = DateTime.UtcNow
        };

        _db.ContestWorks.Add(work);
        await _db.SaveChangesAsync();

        return work;
    }
    public async Task<List<ContestWork>> GetAuthorWorksAsync(int contestId, string authorId)
    {
        return await _db.ContestWorks
            .Where(x => x.PoetryContestId == contestId && x.AuthorId == authorId)
            .OrderByDescending(x => x.SubmittedAtUtc)
            .ToListAsync();
    }
    public async Task PublishWorkAsync(int workId, string moderatorId)
    {
        var work = await _db.ContestWorks
            .Include(x => x.PoetryContest)
            .FirstOrDefaultAsync(x => x.Id == workId);

        if (work == null)
            throw new InvalidOperationException("Работа не найдена.");

        if (work.Status != ContestWorkStatus.PendingModeration)
            throw new InvalidOperationException("Опубликовать можно только работу на модерации.");

        var nextNumber = await _db.ContestWorks
            .Where(x => x.PoetryContestId == work.PoetryContestId && x.IsPublished)
            .Select(x => (int?)x.Number)
            .MaxAsync() ?? 0;

        work.Number = nextNumber + 1;
        work.Status = ContestWorkStatus.Published;
        work.IsPublished = true;
        work.PublishedAtUtc = DateTime.UtcNow;
        work.ModeratedAtUtc = DateTime.UtcNow;
        work.ModeratedById = moderatorId;
        work.RejectionReason = null;

        await _db.SaveChangesAsync();
    }
    public async Task RejectWorkAsync(int workId, string moderatorId, string reason)
    {
        var work = await _db.ContestWorks.FirstOrDefaultAsync(x => x.Id == workId);

        if (work == null)
            throw new InvalidOperationException("Работа не найдена.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new InvalidOperationException("Укажите причину отклонения.");

        work.Status = ContestWorkStatus.Rejected;
        work.IsPublished = false;
        work.RejectionReason = reason.Trim();
        work.ModeratedAtUtc = DateTime.UtcNow;
        work.ModeratedById = moderatorId;

        await _db.SaveChangesAsync();
    }
    public string GetStatusText(ContestWork work)
    {
        return work.Status switch
        {
            ContestWorkStatus.PendingModeration => "Принято на модерацию",
            ContestWorkStatus.Published => "Выставлена в конкурс",
            ContestWorkStatus.Rejected => $"Отклонена. Причина: {work.RejectionReason}",
            _ => "Неизвестный статус"
        };
    }
    public async Task<List<ContestWork>> GetModerationWorksAsync(int contestId)
    {
        return await _db.ContestWorks
            .Include(x => x.Author)
            .Where(x => x.PoetryContestId == contestId)
            .OrderBy(x => x.Status)
            .ThenByDescending(x => x.SubmittedAtUtc)
            .ToListAsync();
    }
    public async Task UpdateWorkAsync(int workId, string authorId, string title, string text)
    {
        var work = await _db.ContestWorks
            .Include(x => x.PoetryContest)
            .FirstOrDefaultAsync(x => x.Id == workId && x.AuthorId == authorId);

        if (work == null)
            throw new InvalidOperationException("Работа не найдена.");

        if (work.PoetryContest.Status >= PoetryContestStatus.Voting)
            throw new InvalidOperationException("Редактирование работ после начала голосования запрещено.");

        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidOperationException("Название работы не может быть пустым.");

        if (string.IsNullOrWhiteSpace(text))
            throw new InvalidOperationException("Текст работы не может быть пустым.");

        work.Title = title.Trim();
        work.Text = text.Trim();

        if (work.Status == ContestWorkStatus.Rejected)
        {
            work.Status = ContestWorkStatus.PendingModeration;
            work.RejectionReason = null;
            work.ModeratedAtUtc = null;
            work.ModeratedById = null;
        }

        await _db.SaveChangesAsync();
    }

}