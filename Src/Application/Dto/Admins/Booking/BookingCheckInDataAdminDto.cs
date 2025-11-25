namespace Core.Application.Dto.Admins
{
    public class BookingCheckInDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id đặt lịch")]
        public Guid BookingId { get; set; }
    }
}