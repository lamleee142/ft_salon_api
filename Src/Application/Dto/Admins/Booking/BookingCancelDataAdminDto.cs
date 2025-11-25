namespace Core.Application.Dto.Admins
{
    public class BookingCancelDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id đặt lịch")]
        public Guid BookingId { get; set; }

        [DisplayName("Lý do hủy")]
        public string? Reason { get; set; }
    }
}