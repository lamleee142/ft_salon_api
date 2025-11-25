namespace Core.Application.Dto.Apps
{
    public class CustomerVerifyOtpAndRegisterDataAppDto : BaseDto
    {
        [Required]
        [MaxLength(20)]
        [DisplayName("Số điện thoại")]
        public string Phone { get; set; }

        [Required]
        [MaxLength(10)]
        [DisplayName("Mã OTP")]
        public string OtpCode { get; set; }

        [Required]
        [MaxLength(200)]
        [DisplayName("Tên")]
        public string Name { get; set; }

        [Required]
        [MaxLength(500)]
        [MinLength(6)]
        [DisplayName("Mật khẩu")]
        public string Password { get; set; }

        [Required]
        [MaxLength(500)]
        [DisplayName("Xác nhận mật khẩu")]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }

        [DisplayName("Giới tính")]
        public Genders? Gender { get; set; }

        [DisplayName("Email")]
        [MaxLength(100)]
        public string? Email { get; set; }
    }
}