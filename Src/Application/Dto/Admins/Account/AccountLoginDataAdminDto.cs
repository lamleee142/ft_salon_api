namespace Core.Application.Dto.Admins
{
    public class AccountLoginDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Tên đăng nhập")]
        public string Username { get; set; }

        [Required]
        [DisplayName("Mật khẩu")]
        public string Password { get; set; }
    }
}