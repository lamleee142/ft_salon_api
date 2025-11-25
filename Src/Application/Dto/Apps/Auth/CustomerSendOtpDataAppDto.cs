namespace Core.Application.Dto.Apps
{
    public class CustomerSendOtpDataAppDto : BaseDto
    {
        [Required]
        [MaxLength(20)]
        [DisplayName("Số điện thoại")]
        public string Phone { get; set; }
    }
}