namespace Core.Domain.Types.Identity.Admin.Account
{
    public class AccountLoginDataAdmin : BaseDto
    {
        public string UserName { get; set; }

        public string Password { get; set; }
    }
}
