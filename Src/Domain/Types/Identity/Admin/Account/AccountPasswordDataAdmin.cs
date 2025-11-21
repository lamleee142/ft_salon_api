namespace Core.Domain.Types.Identity.Admin.Account
{
    public class AccountPasswordDataAdmin : BaseDto
    {
        [Required]
        public string Password { get; set; }
    }
}
