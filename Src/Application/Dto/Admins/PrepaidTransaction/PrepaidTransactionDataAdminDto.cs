using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.PrepaidTransaction>]
    public class PrepaidTransactionDataAdminDto : BaseDataAdminDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Khách hàng")]
        public CustomerItemAdminDto? Customer { get; set; }

        [DisplayName("Loại giao dịch")]
        public PrepaidTransactionTypes Type { get; set; }

        [DisplayName("Số tiền")]
        public decimal Amount { get; set; }

        [DisplayName("Số dư trước")]
        public decimal BalanceBefore { get; set; }

        [DisplayName("Số dư sau")]
        public decimal BalanceAfter { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}