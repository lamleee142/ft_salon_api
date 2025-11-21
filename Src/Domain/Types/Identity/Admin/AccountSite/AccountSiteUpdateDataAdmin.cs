namespace Core.Domain.Types.Identity.Admin.AccountSite
{
    public class AccountSiteUpdateDataAdmin : BaseDto
    {
        [MustWordNumber]
        [MustUpperCase]
        [DisplayName("Mã chức vụ")]
        public string? RoleCode { get; set; }

        [DisplayName("Danh sách quyền hạn")]
        public string? Scope { get; set; }

        //[Required]
        //[MustWordNumber]
        //[MustUpperCase]
        //[DisplayName("Mã app")]
        //public string AppCode { get; set; }
    }
}
