using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects
{
    [DefaultProperty(nameof(Score))]
    [NavigationItem("Конкурсы")]
    [XafDisplayName("Оценка")]
    public class ContestRating : BaseObject
    {
        public ContestRating()
        {
            Score = 3;
            RatedOn = DateTime.Now;
        }

        public virtual Guid? ContestEntryId { get; set; }

        [ForeignKey(nameof(ContestEntryId))]
        [XafDisplayName("Работа")]
        public virtual ContestEntry ContestEntry { get; set; }

        public virtual Guid? VoterId { get; set; }

        [ForeignKey(nameof(VoterId))]
        [XafDisplayName("Пользователь")]
        public virtual ApplicationUser Voter { get; set; }

        [RuleRange(DefaultContexts.Save, 1, 5, CustomMessageTemplate = "Оценка должна быть от 1 до 5.")]
        [XafDisplayName("Оценка")]
        public virtual int Score { get; set; }

        [XafDisplayName("Комментарий")]
        public virtual string Comment { get; set; }

        [XafDisplayName("Дата оценки")]
        public virtual DateTime RatedOn { get; set; }

        public override void OnSaving()
        {
            base.OnSaving();
            SetAutoScoreIfLimitsExceeded();
        }

        private void SetAutoScoreIfLimitsExceeded()
        {
            if (ContestEntry == null || Voter == null) return;
            var objectSpace = ((IObjectSpaceLink)this).ObjectSpace;
            if (objectSpace == null) return;
            var contest = ContestEntry.Contest;
            if (contest == null) return;

            var existingRatings = objectSpace.GetObjects<ContestRating>(
                CriteriaOperator.Parse("Voter = ? AND ContestEntry.Contest = ?", Voter, contest));

            int used5 = 0;
            int used4 = 0;
            int used2 = 0;
            int used1 = 0;
            foreach (ContestRating rating in existingRatings)
            {
                if (rating == this) continue;
                switch (rating.Score)
                {
                    case 5:
                        used5++;
                        break;
                    case 4:
                        used4++;
                        break;
                    case 2:
                        used2++;
                        break;
                    case 1:
                        used1++;
                        break;
                }
            }

            if (Score == 5 && used5 >= 1)
            {
                Score = 3;
            }
            if (Score == 4 && used4 >= 2)
            {
                Score = 3;
            }
            if (Score == 2 && used2 >= 2)
            {
                Score = 3;
            }
            if (Score == 1 && used1 >= 1)
            {
                Score = 3;
            }
        }
    }
}
