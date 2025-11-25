namespace Core.Application.Dto.Apps
{
    public class CustomerLoginDataAppDto : BaseDto
    {
        [Required]
        [MaxLength(20)]
        [DisplayName("Số điện thoại")]
        public string Phone { get; set; }

        [Required]
        [DisplayName("Mật khẩu")]
        public string Password { get; set; }
    }
}