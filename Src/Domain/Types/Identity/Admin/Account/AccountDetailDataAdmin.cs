namespace Core.Domain.Types.Identity.Admin.Account
{
    public class AccountDetailDataAdmin : BaseDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string? AvatarLink { get; set; }

        public string? Username { get; set; }
    }
}
