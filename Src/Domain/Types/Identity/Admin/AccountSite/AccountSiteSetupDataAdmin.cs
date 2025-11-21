namespace Core.Domain.Types.Identity.Admin.AccountSite
{
    public class AccountSiteSetupDataAdmin : BaseDto
    {
        [DisplayName("Danh sách phân quyền theo chi nhánh")]
        public List<AccountSiteSetupItemDataAdmin>? Items { get; set; }
    }

    public class AccountSiteSetupItemDataAdmin : BaseDto
    {
        [DisplayName("Id chi nhánh")]
        public Guid SiteId { get; set; }

        [DisplayName("Danh sách quyền hạn")]
        public string Scope { get; set; }

        [MustWordNumber]
        [MustUpperCase]
        [DisplayName("Mã chức vụ")]
        public string? RoleCode { get; set; }
    }
}
