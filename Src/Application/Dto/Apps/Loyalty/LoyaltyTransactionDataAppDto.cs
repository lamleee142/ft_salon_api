using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Apps
{
    [MapFromEntity<Domain.Entities.PrepaidTransaction>]
    public class LoyaltyTransactionDataAppDto : BaseDataAppDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Loại giao dịch")]
        public PrepaidTransactionTypes Type { get; set; }

        [DisplayName("Số tiền")]
        public decimal Amount { get; set; }

        [DisplayName("Số dư sau")]
        public decimal BalanceAfter { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}