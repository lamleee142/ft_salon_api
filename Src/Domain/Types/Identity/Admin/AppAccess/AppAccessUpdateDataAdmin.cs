namespace Core.Domain.Types.Identity.Admin.AppAccess
{
    public class AppAccessUpdateDataAdmin : BaseDto
    {
        public string? RoleCode { get; set; }

        public string? Scope { get; set; }
    }
}
