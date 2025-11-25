namespace Core.Application.Dto.Admins
{
    public class BookingAddServiceDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id đặt lịch")]
        public Guid BookingId { get; set; }

        [Required]
        [DisplayName("Id dịch vụ")]
        public Guid ServiceCatalogId { get; set; }

        [Required]
        [MinValue(1)]
        [DisplayName("Số lượng")]
        public int Quantity { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}