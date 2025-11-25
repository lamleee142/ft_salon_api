namespace Core.Application.Dto.Admins
{
    public class BookingApplyDiscountDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id đặt lịch")]
        public Guid BookingId { get; set; }

        [Required]
        [MinValue(0)]
        [DisplayName("Số tiền giảm giá")]
        public decimal DiscountAmount { get; set; }

        [DisplayName("Lý do giảm giá")]
        public string? Reason { get; set; }
    }
}