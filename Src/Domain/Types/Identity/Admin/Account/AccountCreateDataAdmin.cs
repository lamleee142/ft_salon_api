namespace Core.Domain.Types.Identity.Admin.Account
{
    public class AccountCreateDataAdmin : BaseDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string? AvatarLink { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }

        [MustEmail]
        public string? Email { get; set; }

        [MustPhone]
        public string? PhoneNumber { get; set; }
    }
}
