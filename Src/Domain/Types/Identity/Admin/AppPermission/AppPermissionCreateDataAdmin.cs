namespace Core.Domain.Types.Identity.Admin.AppPermission
{
    public class AppPermissionCreateDataAdmin : BaseDto
    {
        [Required]
        [MustRegExr(@"^[a-z0-9.]+$", "[a-z0-9.]")]
        public string Code { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public Guid AppId { get; set; }

        public string? Group { get; set; }

        public string? Description { get; set; }
    }
}
