namespace Core.Domain.Types.Identity.Admin.AppPermission
{
    public class AppPermissionUpdateDataAdmin : BaseDto
    {
        public string? Name { get; set; }

        public string? Group { get; set; }

        public string? Description { get; set; }
    }
}
