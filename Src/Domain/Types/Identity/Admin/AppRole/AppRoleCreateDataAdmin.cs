namespace Core.Domain.Types.Identity.Admin.AppRole
{
    public class AppRoleCreateDataAdmin : BaseDto
    {
        [Required]
        [MustUpperCase]
        [MustWordNumber]
        public string Code { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public Guid AppId { get; set; }
    }
}
