namespace Core.Application.Dto.Apps
{
    public class TopUpConfirmDataAppDto : BaseDto
    {
        [Required]
        [DisplayName("Id giao dịch")]
        public Guid TransactionId { get; set; }

        [Required]
        [MinValue(0)]
        [DisplayName("Số tiền")]
        public decimal Amount { get; set; }

        [Required]
        [DisplayName("Nội dung chuyển khoản")]
        public string Content { get; set; }
    }
}