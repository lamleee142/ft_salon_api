using Core.Domain.Types.Identity.Admin.Account;
using Core.Domain.Types.Identity.Admin.Site;

namespace Core.Domain.Types.Identity.Admin.AccountSite
{
    public class AccountSiteDataAdmin : BaseDataAdmin
    {
        [DisplayName("Access Scope")]
        public string Scope { get; set; }

        [DisplayName("Id chức vụ")]
        public Guid? RoleId { get; set; }

        [DisplayName("Mã chức vụ")]
        public string RoleCode { get; set; }

        [DisplayName("Chi nhánh")]
        public SiteDataAdmin Site { get; set; }

        [DisplayName("Tài khoản")]
        public AccountDataAdmin Account { get; set; }
    }
}
