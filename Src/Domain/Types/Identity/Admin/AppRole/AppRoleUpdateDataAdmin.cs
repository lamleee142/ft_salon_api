namespace Core.Domain.Types.Identity.Admin.AppRole
{
    public class AppRoleUpdateDataAdmin : BaseDto
    {
        [DisplayName("Tên gọi")]
        public string? Name { get; set; }
    }
}
