using DevExpress.ExpressApp;
using DevExpress.ExpressApp.ConditionalAppearance;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Security;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace RhymeContest.Module.BusinessObjects
{
    [NavigationItem("Администрирование")]
    public class ApplicationUser : PermissionPolicyUser, ISecurityUserWithLoginInfo, ISecurityUserLockout
    {
        
        [Browsable(true), DisplayName("Имя для отображения")]
        public virtual string DisplayName { get; set; } = "DisplayName";

        [Browsable(false)]
        public virtual int AccessFailedCount { get; set; }

        [Browsable(false)]
        public virtual DateTime LockoutEnd { get; set; }

        [Browsable(false)]
        [NonCloneable]
        [DevExpress.ExpressApp.DC.Aggregated]
        public virtual IList<ApplicationUserLoginInfo> UserLogins { get; set; } = new ObservableCollection<ApplicationUserLoginInfo>();

        [Browsable(false)]
        [InverseProperty(nameof(ContestRating.Voter))]
        public virtual IList<ContestRating> Ratings { get; set; } = new ObservableCollection<ContestRating>();

        public override void OnSaving()
        {
            base.OnSaving();
            AssignDefaultReaderRole();
        }

        private void AssignDefaultReaderRole()
        {
            if (Roles != null && Roles.Count > 0)
            {
                return;
            }
            var objectSpace = ((IObjectSpaceLink)this).ObjectSpace;
            if (objectSpace == null)
            {
                return;
            }
            var readerRole = objectSpace.FirstOrDefault<PermissionPolicyRole>(role => role.Name == "Reader");
            if (readerRole != null)
            {
                Roles.Add(readerRole);
            }
        }

        IEnumerable<ISecurityUserLoginInfo> IOAuthSecurityUser.UserLogins => UserLogins.OfType<ISecurityUserLoginInfo>();

        ISecurityUserLoginInfo ISecurityUserWithLoginInfo.CreateUserLoginInfo(string loginProviderName, string providerUserKey)
        {
            ApplicationUserLoginInfo result = ((IObjectSpaceLink)this).ObjectSpace.CreateObject<ApplicationUserLoginInfo>();
            result.LoginProviderName = loginProviderName;
            result.ProviderUserKey = providerUserKey;
            result.User = this;
            return result;
        }
    }
}
