namespace Core.Domain.Types.Identity.Admin.AccountSite
{
    public class AccountSiteGetAllSiteByScopeInputAdmin : BaseDto
    {
        [Required]
        [DisplayName("Id định danh tài khoản")]
        public Guid AccountId { get; set; }

        [Required]
        [MustWordNumber]
        [MustUpperCase]
        [DisplayName("Mã App")]
        public string AppCode { get; set; }

        [Required]
        [DisplayName("Danh sách phân quyền")]
        public List<string> Scopes { get; set; }

        [DisplayName("Danh sách quyền")]
        public List<string>? RoleCodes { get; set; }
    }
}
