namespace Core.Application.Dto.Apps
{
    public class TopUpRequestDataAppDto : BaseDto
    {
        [Required]
        [MinValue(10000)]
        [DisplayName("Số tiền nạp")]
        public decimal Amount { get; set; }
    }
}