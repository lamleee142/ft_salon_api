using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.Booking>(true)]
    public class BookingUpdateDataAdminDto : BaseDto
    {
        [MaxLength(100)]
        [MustTrim]
        [DisplayName("Mã đặt lịch")]
        public string? Code { get; set; }

        [DisplayName("Ngày giờ đặt lịch")]
        public DateTime? BookingDateTime { get; set; }

        [DisplayName("Id khách hàng")]
        public Guid? CustomerId { get; set; }

        [DisplayName("Id chi nhánh")]
        public Guid? BranchId { get; set; }

        [DisplayName("Id nhân viên được phân công")]
        public Guid? AssignedStaffId { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}