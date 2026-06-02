using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RhymeContest.Data.Entities;

namespace RhymeContest.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser, IdentityRole, string>(options)
{
    public DbSet<PoetryContest> PoetryContests => Set<PoetryContest>();
    public DbSet<ContestTopic> ContestTopics => Set<ContestTopic>();
    public DbSet<ContestTopicType> ContestTopicTypes => Set<ContestTopicType>();
    public DbSet<ContestWork> ContestWorks => Set<ContestWork>();
    public DbSet<ContestWorkImage> ContestWorkImages => Set<ContestWorkImage>();
    public DbSet<ContestVote> ContestVotes => Set<ContestVote>();
    public DbSet<ContestVoteItem> ContestVoteItems => Set<ContestVoteItem>();
    public DbSet<ContestVoteOption> ContestVoteOptions => Set<ContestVoteOption>();
    public DbSet<ContestReview> ContestReviews => Set<ContestReview>();
    public DbSet<ContestPublicationPost> ContestPublicationPosts => Set<ContestPublicationPost>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>().ToTable("AppUsers");
        builder.Entity<IdentityRole>().ToTable("AppRoles");
        builder.Entity<IdentityUserRole<string>>().ToTable("AppUserRoles");
        builder.Entity<IdentityUserClaim<string>>().ToTable("AppUserClaims");
        builder.Entity<IdentityUserLogin<string>>().ToTable("AppUserLogins");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("AppRoleClaims");
        builder.Entity<IdentityUserToken<string>>().ToTable("AppUserTokens");

        builder.Entity<PoetryContest>(entity =>
        {
            entity.ToTable("PoetryContests");

            entity.Property(x => x.Title)
                .HasMaxLength(300)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasMaxLength(4000);

            entity.Property(x => x.Status)
                .HasConversion<int>();

            entity.HasOne(x => x.Moderator)
                .WithMany()
                .HasForeignKey(x => x.ModeratorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(x => x.Topics)
                .WithOne(x => x.PoetryContest)
                .HasForeignKey(x => x.PoetryContestId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(x => x.Works)
                .WithOne(x => x.PoetryContest)
                .HasForeignKey(x => x.PoetryContestId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(x => x.Votes)
                .WithOne(x => x.PoetryContest)
                .HasForeignKey(x => x.PoetryContestId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(x => x.Reviews)
                .WithOne(x => x.PoetryContest)
                .HasForeignKey(x => x.PoetryContestId)
                .OnDelete(DeleteBehavior.NoAction);

            entity.HasMany(x => x.PublicationPosts)
                .WithOne(x => x.PoetryContest)
                .HasForeignKey(x => x.PoetryContestId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(x => x.VoteOptions)
                .WithOne(x => x.PoetryContest)
                .HasForeignKey(x => x.PoetryContestId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ContestTopicType>(entity =>
        {
            entity.ToTable("ContestTopicTypes");

            entity.Property(x => x.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasMaxLength(1000);

            entity.HasIndex(x => x.Name)
                .IsUnique();

            entity.HasData(
                new ContestTopicType { Id = 1, Name = "ТЕМА", Description = "Стихотворение по заданной теме.", IsActive = true, SortOrder = 1 },
                new ContestTopicType { Id = 2, Name = "СТРОКА", Description = "Стихотворение с обязательным использованием заданной строки.", IsActive = true, SortOrder = 2 },
                new ContestTopicType { Id = 3, Name = "КАРТИНКА", Description = "Стихотворение по мотиву изображения.", IsActive = true, SortOrder = 3 },
                new ContestTopicType { Id = 4, Name = "ВОЛЬНИЦА", Description = "Стихотворение по набору слов или свободному заданию.", IsActive = true, SortOrder = 4 },
                new ContestTopicType { Id = 5, Name = "АКРОСТИХ", Description = "Стихотворение, в котором начальные буквы строк образуют слово или фразу.", IsActive = true, SortOrder = 5 },
                new ContestTopicType { Id = 6, Name = "БУРИМЕ", Description = "Стихотворение на заданные рифмы.", IsActive = true, SortOrder = 6 },
                new ContestTopicType { Id = 7, Name = "ТАНКА", Description = "Стихотворение в форме танка.", IsActive = true, SortOrder = 7 },
                new ContestTopicType { Id = 8, Name = "ХОККУ", Description = "Стихотворение в форме хокку.", IsActive = true, SortOrder = 8 },
                new ContestTopicType { Id = 9, Name = "ПЕРЕВОД", Description = "Поэтический перевод заданного текста.", IsActive = true, SortOrder = 9 },
                new ContestTopicType { Id = 10, Name = "ЭКСПРОМТ", Description = "Работа, написанная на быстрое или внезапное задание.", IsActive = true, SortOrder = 10 }
            );
        });

        builder.Entity<ContestTopic>(entity =>
        {
            entity.ToTable("ContestTopics");

            entity.Property(x => x.TopicText)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasMaxLength(4000);

            entity.Property(x => x.ImageUrl)
                .HasMaxLength(1000);

            entity.Property(x => x.AuthorName)
                .HasMaxLength(300);

            entity.Property(x => x.IsActive)
                .IsRequired();

            entity.HasOne(x => x.PoetryContest)
                .WithMany(x => x.Topics)
                .HasForeignKey(x => x.PoetryContestId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.ContestTopicType)
                .WithMany()
                .HasForeignKey(x => x.ContestTopicTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ContestWork>(entity =>
        {
            entity.ToTable("ContestWorks");

            entity.Property(x => x.Title)
                .HasMaxLength(300)
                .IsRequired();

            entity.Property(x => x.TopicLine)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(x => x.Text)
                .IsRequired();

            entity.Property(x => x.Status)
                .HasConversion<int>();

            entity.Property(x => x.RejectionReason)
                .HasMaxLength(1000);

            entity.HasOne(x => x.Author)
                .WithMany()
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => new { x.PoetryContestId, x.Number })
                .IsUnique();

            entity.HasMany(x => x.Images)
                .WithOne(x => x.ContestWork)
                .HasForeignKey(x => x.ContestWorkId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ContestWorkImage>(entity =>
        {
            entity.ToTable("ContestWorkImages");

            entity.Property(x => x.Url)
                .HasMaxLength(1000)
                .IsRequired();

            entity.Property(x => x.Caption)
                .HasMaxLength(500);
        });

        builder.Entity<ContestPublicationPost>(entity =>
        {
            entity.ToTable("ContestPublicationPosts");

            entity.Property(x => x.Content)
                .IsRequired();

            entity.HasOne(x => x.ContestWork)
                .WithMany()
                .HasForeignKey(x => x.ContestWorkId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ContestVote>(entity =>
        {
            entity.ToTable("ContestVotes");

            entity.HasIndex(x => new { x.PoetryContestId, x.VoterId })
                .IsUnique();

            entity.HasOne(x => x.Voter)
                .WithMany()
                .HasForeignKey(x => x.VoterId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.DelegatedByAuthor)
                .WithMany()
                .HasForeignKey(x => x.DelegatedByAuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(x => x.Items)
                .WithOne(x => x.ContestVote)
                .HasForeignKey(x => x.ContestVoteId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ContestVoteItem>(entity =>
        {
            entity.ToTable("ContestVoteItems");

            entity.HasIndex(x => new { x.ContestVoteId, x.ContestWorkId })
                .IsUnique();

            entity.HasOne(x => x.ContestWork)
                .WithMany(x => x.VoteItems)
                .HasForeignKey(x => x.ContestWorkId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ContestVoteOption>(entity =>
        {
            entity.ToTable("ContestVoteOptions");

            entity.Property(x => x.Title)
                .HasMaxLength(300)
                .IsRequired();

            entity.HasIndex(x => new { x.PoetryContestId, x.Value })
                .IsUnique();
        });

        builder.Entity<ContestReview>(entity =>
        {
            entity.ToTable("ContestReviews");

            entity.Property(x => x.Text)
                .IsRequired();

            entity.HasOne(x => x.Author)
                .WithMany()
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.ContestWork)
                .WithMany()
                .HasForeignKey(x => x.ContestWorkId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}