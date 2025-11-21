namespace Core.Domain.Types.Identity.Admin.AppAccess
{
    public class AppAccessCreateDataAdmin : BaseDto
    {
        [Required]
        public Guid AccountId { get; set; }

        [Required]
        public string AppCode { get; set; }

        [Required]
        public string Scope { get; set; }

        [MustUpperCase]
        [MustWordNumber]
        public string? RoleCode { get; set; }
    }
}
