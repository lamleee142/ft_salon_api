namespace Core.Domain.Types.Identity.Admin.Account
{
    public class AccountDataAdmin : BaseDataAdmin
    {
        [DisplayName("Tên gọi")]
        public string Name { get; set; }

        [DisplayName("Link avatar")]
        public string? AvatarLink { get; set; }
    }
}
