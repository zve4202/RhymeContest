using DevExpress.ExpressApp.Design;
using DevExpress.ExpressApp.EFCore.DesignTime;
using DevExpress.ExpressApp.EFCore.Updating;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RhymeContest.Module.BusinessObjects
{
    [TypesInfoInitializer(typeof(DbContextTypesInfoInitializer<RhymeContestEFCoreDbContext>))]
    public class RhymeContestEFCoreDbContext : DbContext
    {
        public RhymeContestEFCoreDbContext(DbContextOptions<RhymeContestEFCoreDbContext> options) : base(options)
        {
        }
        //public DbSet<ModuleInfo> ModulesInfo { get; set; }
        public DbSet<ModelDifference> ModelDifferences { get; set; }
        public DbSet<ModelDifferenceAspect> ModelDifferenceAspects { get; set; }
        public DbSet<PermissionPolicyRole> Roles { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.ApplicationUser> Users { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.ApplicationUserLoginInfo> UserLoginsInfo { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.Contest> Contests { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.ContestEntry> ContestEntries { get; set; }
        public DbSet<RhymeContest.Module.BusinessObjects.ContestRating> ContestRatings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.UseDeferredDeletion(this);
            modelBuilder.UseOptimisticLock();
            modelBuilder.SetOneToManyAssociationDeleteBehavior(DeleteBehavior.SetNull, DeleteBehavior.Cascade);
            modelBuilder.HasChangeTrackingStrategy(ChangeTrackingStrategy.ChangingAndChangedNotificationsWithOriginalValues);
            modelBuilder.UsePropertyAccessMode(PropertyAccessMode.PreferFieldDuringConstruction);
            modelBuilder.Entity<RhymeContest.Module.BusinessObjects.ApplicationUserLoginInfo>(b =>
            {
                b.HasIndex(nameof(DevExpress.ExpressApp.Security.ISecurityUserLoginInfo.LoginProviderName), nameof(DevExpress.ExpressApp.Security.ISecurityUserLoginInfo.ProviderUserKey)).IsUnique();
            });
            modelBuilder.Entity<RhymeContest.Module.BusinessObjects.ContestRating>(b =>
            {
                b.HasIndex(nameof(RhymeContest.Module.BusinessObjects.ContestRating.ContestEntryId), nameof(RhymeContest.Module.BusinessObjects.ContestRating.VoterId)).IsUnique();
                b.HasOne(cr => cr.ContestEntry)
                    .WithMany(ce => ce.Ratings)
                    .HasForeignKey(cr => cr.ContestEntryId);
                b.HasOne(cr => cr.Voter)
                    .WithMany(u => u.Ratings)
                    .HasForeignKey(cr => cr.VoterId);
            });
            modelBuilder.Entity<ModelDifference>()
                .HasMany(t => t.Aspects)
                .WithOne(t => t.Owner)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
