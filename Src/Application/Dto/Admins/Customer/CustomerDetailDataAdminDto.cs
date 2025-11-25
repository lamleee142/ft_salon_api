using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.Customer>]
    public class CustomerDetailDataAdminDto : CustomerDataAdminDto
    {
        [DisplayName("Lịch sử đặt lịch")]
        public List<BookingItemAdminDto>? Bookings { get; set; }

        [DisplayName("Lịch sử nạp tiền")]
        public List<PrepaidTransactionItemAdminDto>? PrepaidTransactions { get; set; }
    }

    [MapFromEntity<Domain.Entities.PrepaidTransaction>]
    public class PrepaidTransactionItemAdminDto : BaseDataAdminDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Loại")]
        public PrepaidTransactionTypes Type { get; set; }

        [DisplayName("Số tiền")]
        public decimal Amount { get; set; }

        [DisplayName("Số dư sau")]
        public decimal BalanceAfter { get; set; }
    }
}