namespace Core.Domain.Types.Identity.Admin.AppRole
{
    public class AppRoleSetupItem : BaseDto
    {
        public Guid? Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public string[] PermissionCodes { get; set; }
    }
}
