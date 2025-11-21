namespace Core.Domain.Types.Identity.Admin.AccountSite
{
    public class AccountSiteFilterAdmin : BaseFilterAdmin
    {
        [Required]
        public Guid AccountId { get; set; }

        [Required]
        public Guid SiteId { get; set; }

        [Required]
        public string AppCode { get; set; }
    }
}
