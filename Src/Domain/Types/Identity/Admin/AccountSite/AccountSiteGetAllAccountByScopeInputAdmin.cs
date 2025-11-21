namespace Core.Domain.Types.Identity.Admin.AccountSite
{
    public class AccountSiteGetAllAccountByScopeInputAdmin : BaseDto
    {
        [Required]
        [DisplayName("Id định danh chi nhánh")]
        public Guid SiteId { get; set; }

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
