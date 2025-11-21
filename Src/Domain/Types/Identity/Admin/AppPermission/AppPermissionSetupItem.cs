namespace Core.Domain.Types.Identity.Admin.AppPermission
{
    public class AppPermissionSetupItem : BaseDto
    {
        public Guid? Id { get; set; }

        public string Code { get; set; }

        public string? Group { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }
    }
}
