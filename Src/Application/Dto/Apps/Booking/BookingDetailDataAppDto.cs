using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Apps
{
    [MapFromEntity<Domain.Entities.Booking>]
    public class BookingDetailDataAppDto : BookingDataAppDto
    {
        [DisplayName("Danh sách dịch vụ")]
        public List<BookingServiceItemDataAppDto>? BookingServiceItems { get; set; }

        [DisplayName("Thanh toán")]
        public PaymentItemAppDto? Payment { get; set; }

        [DisplayName("Thời gian check-in")]
        public DateTime? CheckInTime { get; set; }

        [DisplayName("Thời gian bắt đầu")]
        public DateTime? StartTime { get; set; }

        [DisplayName("Thời gian kết thúc")]
        public DateTime? EndTime { get; set; }
    }

    [MapFromEntity<Domain.Entities.BookingServiceItem>]
    public class BookingServiceItemDataAppDto : BaseDataAppDto
    {
        [DisplayName("Dịch vụ")]
        public ServiceCatalogItemAppDto? ServiceCatalog { get; set; }

        [DisplayName("Số lượng")]
        public int Quantity { get; set; }

        [DisplayName("Đơn giá")]
        public decimal UnitPrice { get; set; }

        [DisplayName("Thành tiền")]
        public decimal Amount { get; set; }
    }

    [MapFromEntity<Domain.Entities.ServiceCatalog>]
    public class ServiceCatalogItemAppDto : BaseDataAppDto
    {
        [DisplayName("Tên")]
        public string Name { get; set; }

        [DisplayName("Thời gian thực hiện (phút)")]
        public int? DurationMinutes { get; set; }
    }

    [MapFromEntity<Domain.Entities.Payment>]
    public class PaymentItemAppDto : BaseDataAppDto
    {
        [DisplayName("Tổng tiền")]
        public decimal TotalAmount { get; set; }

        [DisplayName("Số tiền đã thanh toán")]
        public decimal PaidAmount { get; set; }

        [DisplayName("Số tiền còn lại")]
        public decimal RemainingAmount { get; set; }

        [DisplayName("Trạng thái")]
        public PaymentStates State { get; set; }
    }
}