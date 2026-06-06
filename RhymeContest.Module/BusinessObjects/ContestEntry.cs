using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.Validation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace RhymeContest.Module.BusinessObjects
{
    [DefaultProperty(nameof(PoemTitle))]
    [NavigationItem("Конкурсы")]
    [XafDisplayName("Стих")]
    public class ContestEntry : BaseObject
    {
        public ContestEntry()
        {
            Ratings = new ObservableCollection<ContestRating>();
        }

        [RuleRequiredField(DefaultContexts.Save)]
        [XafDisplayName("Название темы")]
        public virtual string TopicName { get; set; }

        [RuleRequiredField(DefaultContexts.Save)]
        [XafDisplayName("Название стиха")]
        public virtual string PoemTitle { get; set; }

        [XafDisplayName("Текст стиха")]
        public virtual string PoemText { get; set; }

        [XafDisplayName("Картинка")]
        public virtual byte[] Picture { get; set; }

        [InverseProperty(nameof(Contest.Entries))]
        [XafDisplayName("Конкурс")]
        public virtual Contest Contest { get; set; }

        [InverseProperty(nameof(ContestRating.ContestEntry))]
        [XafDisplayName("Оценки")]
        public virtual IList<ContestRating> Ratings { get; set; }

        [Browsable(false)]
        public virtual int ScoreSum
        {
            get
            {
                int result = 0;
                if (Ratings == null) return result;
                foreach (ContestRating rating in Ratings)
                {
                    result += rating.Score;
                }
                return result;
            }
        }
    }
}
