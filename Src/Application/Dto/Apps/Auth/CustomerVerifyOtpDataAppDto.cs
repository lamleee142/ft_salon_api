namespace Core.Application.Dto.Apps
{
    public class CustomerVerifyOtpDataAppDto : BaseDto
    {
        [Required]
        [MaxLength(20)]
        [DisplayName("Số điện thoại")]
        public string Phone { get; set; }

        [Required]
        [MaxLength(10)]
        [DisplayName("Mã OTP")]
        public string OtpCode { get; set; }
    }
}