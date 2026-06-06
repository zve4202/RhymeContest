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
    public enum ContestStatus
    {
        [XafDisplayName("Объявлен")]
        Announced,
        [XafDisplayName("Открыт")]
        Open,
        [XafDisplayName("Открыто голосование")]
        VotingOpen,
        [XafDisplayName("Итоги конкурса")]
        Results,
        [XafDisplayName("Закрыт")]
        Closed
    }

    [DefaultProperty(nameof(Title))]
    [NavigationItem("Конкурсы")]
    [XafDisplayName("Конкурс")]
    public class Contest : BaseObject
    {
        public Contest()
        {
            Entries = new ObservableCollection<ContestEntry>();
            Status = ContestStatus.Announced;
        }

        [RuleRequiredField(DefaultContexts.Save)]
        [XafDisplayName("Название конкурса")]
        public virtual string Title { get; set; }

        [XafDisplayName("Описание конкурса")]
        public virtual string Description { get; set; }

        [XafDisplayName("Статус конкурса")]
        public virtual ContestStatus Status { get; set; }

        [XafDisplayName("Дата открытия")]
        public virtual DateTime? StartDate { get; set; }

        [XafDisplayName("Дата завершения")]
        public virtual DateTime? EndDate { get; set; }

        [InverseProperty(nameof(ContestEntry.Contest))]
        [XafDisplayName("Работы конкурса")]
        public virtual IList<ContestEntry> Entries { get; set; }
    }
}
