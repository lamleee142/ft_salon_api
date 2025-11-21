namespace Core.Domain.Types.Identity.Admin.App
{
    public class AppFilterAdmin : BaseFilterAdmin
    {
        [Required]
        public string Code { get; set; }
    }
}
