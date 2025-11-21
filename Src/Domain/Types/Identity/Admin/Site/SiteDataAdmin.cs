namespace Core.Domain.Types.Identity.Admin.Site
{
    public class SiteDataAdmin : BaseDataAdmin
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Tên gọi")]
        public string Name { get; set; }
    }
}
