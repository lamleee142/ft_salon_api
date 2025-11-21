namespace Core.Domain.Types.Identity.Admin.Account.Response
{
    public class AccountLoginResponseDataAdmin : BaseDto
    {
        public string AccessToken { get; set; }

        public string RefreshToken { get; set; }
    }
}
