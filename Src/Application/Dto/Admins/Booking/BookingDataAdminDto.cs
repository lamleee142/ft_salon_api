using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.Booking>]
    public class BookingDataAdminDto : BookingItemAdminDto
    {
        [DisplayName("Loại")]
        public bool IsWalkIn { get; set; }

        [DisplayName("Khách hàng")]
        public CustomerItemAdminDto? Customer { get; set; }

        [DisplayName("Chi nhánh")]
        public BranchItemAdminDto? Branch { get; set; }

        [DisplayName("Nhân viên")]
        public StaffItemAdminDto? AssignedStaff { get; set; }

        [DisplayName("Tổng tiền")]
        public decimal TotalAmount { get; set; }

        [DisplayName("Giảm giá")]
        public decimal DiscountAmount { get; set; }
    }

    [MapFromEntity<Domain.Entities.Booking>]
    public class BookingItemAdminDto : BaseDataAdminDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Ngày giờ đặt lịch")]
        public DateTime BookingDateTime { get; set; }

        [DisplayName("Trạng thái")]
        public BookingStates State { get; set; }

        [DisplayName("Tổng tiền")]
        public decimal FinalAmount { get; set; }
    }
}