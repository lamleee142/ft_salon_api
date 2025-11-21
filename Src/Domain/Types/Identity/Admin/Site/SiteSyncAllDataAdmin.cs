namespace Core.Domain.Types.Identity.Admin.Site
{
    public class SiteSyncAllDataAdmin : BaseDto
    {
        [Required]
        [MustWordNumber]
        [MustUpperCase]
        [DisplayName("Mã app")]
        public string AppCode { get; set; }

        [DisplayName("Danh sách chi nhánh")]
        public List<SiteItemAdmin>? Sites { get; set; }
    }

    public class SiteItemAdmin : BaseDto
    {
        [DisplayName("Id định danh")]
        public Guid Id { get; set; }

        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Tên gọi")]
        public string Name { get; set; }
    }
}
