using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.Booking>]
    public class BookingDetailDataAdminDto : BookingDataAdminDto
    {
        [DisplayName("Danh sách dịch vụ")]
        public List<BookingServiceItemDataAdminDto>? BookingServiceItems { get; set; }

        [DisplayName("Thanh toán")]
        public PaymentDataAdminDto? Payment { get; set; }

        [DisplayName("Thời gian check-in")]
        public DateTime? CheckInTime { get; set; }

        [DisplayName("Thời gian bắt đầu")]
        public DateTime? StartTime { get; set; }

        [DisplayName("Thời gian kết thúc")]
        public DateTime? EndTime { get; set; }

        [DisplayName("Thời gian no-show")]
        public DateTime? NoShowTime { get; set; }
    }

    [MapFromEntity<Domain.Entities.BookingServiceItem>]
    public class BookingServiceItemDataAdminDto : BaseDataAdminDto
    {
        [DisplayName("Dịch vụ")]
        public ServiceCatalogItemAdminDto? ServiceCatalog { get; set; }

        [DisplayName("Số lượng")]
        public int Quantity { get; set; }

        [DisplayName("Đơn giá")]
        public decimal UnitPrice { get; set; }

        [DisplayName("Thành tiền")]
        public decimal Amount { get; set; }
    }

    [MapFromEntity<Domain.Entities.ServiceCatalog>]
    public class ServiceCatalogItemAdminDto : BaseDataAdminDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Tên")]
        public string Name { get; set; }
    }

    [MapFromEntity<Domain.Entities.Payment>]
    public class PaymentDataAdminDto : BaseDataAdminDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Tổng tiền")]
        public decimal TotalAmount { get; set; }

        [DisplayName("Số tiền đã thanh toán")]
        public decimal PaidAmount { get; set; }

        [DisplayName("Số tiền còn lại")]
        public decimal RemainingAmount { get; set; }

        [DisplayName("Phương thức thanh toán")]
        public PaymentMethodTypes PaymentMethod { get; set; }

        [DisplayName("Trạng thái")]
        public PaymentStates State { get; set; }
    }
}