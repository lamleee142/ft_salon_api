namespace Core.Application.Dto.Admins
{
    public class BookingCompleteDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id đặt lịch")]
        public Guid BookingId { get; set; }
    }
}