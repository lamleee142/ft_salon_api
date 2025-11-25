using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.Booking>(
        nameof(Domain.Entities.Booking.Code),
        nameof(Domain.Entities.Booking.TotalAmount),
        nameof(Domain.Entities.Booking.DiscountAmount),
        nameof(Domain.Entities.Booking.FinalAmount))]
    public class BookingCreateDataAdminDto : BaseDto
    {
        //[MaxLength(100)]
        //[MustTrim]
        //[DisplayName("Mã đặt lịch")]
        //public string? Code { get; set; }

        [Required]
        [DisplayName("Ngày giờ đặt lịch")]
        public DateTime BookingDateTime { get; set; }

        [DisplayName("Loại")]
        public bool IsWalkIn { get; set; }

        [DisplayName("Id khách hàng")]
        public Guid? CustomerId { get; set; }

        [Required]
        [DisplayName("Id chi nhánh")]
        public Guid BranchId { get; set; }

        [DisplayName("Id nhân viên được phân công")]
        public Guid? AssignedStaffId { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }

        [DisplayName("Danh sách dịch vụ")]
        public List<BookingServiceItemCreateDataAdminDto>? BookingServiceItems { get; set; }
    }

    public class BookingServiceItemCreateDataAdminDto : BaseDto
    {
        [Required]
        [DisplayName("Id dịch vụ")]
        public Guid ServiceCatalogId { get; set; }

        [Required]
        [MinValue(1)]
        [DisplayName("Số lượng")]
        public int Quantity { get; set; }

        [Required]
        [MinValue(0)]
        [DisplayName("Đơn giá")]
        public decimal UnitPrice { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}