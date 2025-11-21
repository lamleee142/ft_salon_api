namespace Core.Domain.Types.Identity.Admin.Account
{
    public class AccountUpdateDataAdmin : BaseDto
    {
        public string? Name { get; set; }

        public string? AvatarLink { get; set; }
    }
}
