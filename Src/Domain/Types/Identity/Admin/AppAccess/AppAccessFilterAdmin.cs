namespace Core.Domain.Types.Identity.Admin.AppAccess
{
    public class AppAccessFilterAdmin : BaseFilterAdmin
    {
        [Required]
        public Guid AccountId { get; set; }

        [Required]
        public string AppCode { get; set; }
    }
}
