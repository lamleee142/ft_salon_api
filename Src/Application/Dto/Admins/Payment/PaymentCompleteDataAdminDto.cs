namespace Core.Application.Dto.Admins
{
    public class PaymentCompleteDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id thanh toán")]
        public Guid PaymentId { get; set; }

        [Required]
        [MinValue(0)]
        [DisplayName("Số tiền thanh toán")]
        public decimal PaidAmount { get; set; }

        [Required]
        [DisplayName("Phương thức thanh toán")]
        public PaymentMethodTypes PaymentMethod { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}