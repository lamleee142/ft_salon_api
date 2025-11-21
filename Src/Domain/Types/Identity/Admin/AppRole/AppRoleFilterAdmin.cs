namespace Core.Domain.Types.Identity.Admin.AppRole
{
    public class AppRoleFilterAdmin : BaseFilterAdmin
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Tên gọi")]
        public string? Name { get; set; }

        [DisplayName("Mã ứng dụng")]
        public string? AppCode { get; set; }
    }
}
