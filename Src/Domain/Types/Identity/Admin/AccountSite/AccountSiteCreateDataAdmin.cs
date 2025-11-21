namespace Core.Domain.Types.Identity.Admin.AccountSite
{
    public class AccountSiteCreateDataAdmin : BaseDto
    {
        [Required]
        public Guid AccountId { get; set; }

        [Required]
        public Guid SiteId { get; set; }

        [Required]
        [MustWordNumber]
        [MustUpperCase]
        [DisplayName("Mã App")]
        public string AppCode { get; set; }

        [MustWordNumber]
        [MustUpperCase]
        [DisplayName("Mã chức vụ")]
        public string? RoleCode { get; set; }

        public string Scope { get; set; }
    }
}
