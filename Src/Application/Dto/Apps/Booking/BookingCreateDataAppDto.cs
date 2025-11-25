namespace Core.Application.Dto.Apps
{
    public class BookingCreateDataAppDto : BaseDto
    {
        [Required]
        [DisplayName("Id chi nhánh")]
        public Guid BranchId { get; set; }

        [DisplayName("Id nhân viên (tùy chọn)")]
        public Guid? StaffId { get; set; }

        [Required]
        [DisplayName("Ngày đặt lịch")]
        public DateOnly BookingDate { get; set; }

        [Required]
        [DisplayName("Giờ đặt lịch")]
        public TimeOnly BookingTime { get; set; }

        [Required]
        [DisplayName("Danh sách Id dịch vụ")]
        public List<Guid> ServiceCatalogIds { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}