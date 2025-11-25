using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Apps
{
    [MapFromEntity<Domain.Entities.Booking>]
    public class BookingDataAppDto : BaseDataAppDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Ngày giờ đặt lịch")]
        public DateTime BookingDateTime { get; set; }

        [DisplayName("Trạng thái")]
        public BookingStates State { get; set; }

        [DisplayName("Chi nhánh")]
        public BranchItemAppDto? Branch { get; set; }

        [DisplayName("Nhân viên")]
        public StaffItemAppDto? AssignedStaff { get; set; }

        [DisplayName("Tổng tiền")]
        public decimal TotalAmount { get; set; }

        [DisplayName("Giảm giá")]
        public decimal DiscountAmount { get; set; }

        [DisplayName("Tổng tiền sau giảm giá")]
        public decimal FinalAmount { get; set; }
    }

    [MapFromEntity<Domain.Entities.Branch>]
    public class BranchItemAppDto : BaseDataAppDto
    {
        [DisplayName("Tên")]
        public string Name { get; set; }

        [DisplayName("Địa chỉ")]
        public string? Address { get; set; }

        [DisplayName("Số điện thoại")]
        public string? Phone { get; set; }
    }

    [MapFromEntity<Domain.Entities.Staff>]
    public class StaffItemAppDto : BaseDataAppDto
    {
        [DisplayName("Tên")]
        public string Name { get; set; }
    }
}