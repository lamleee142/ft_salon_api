using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Apps
{
    [MapFromEntity<Domain.Entities.Customer>]
    public class LoyaltyDataAppDto : BaseDataAppDto
    {
        [DisplayName("Tên")]
        public string Name { get; set; }

        [DisplayName("Tổng chi tiêu")]
        public decimal TotalSpent { get; set; }

        [DisplayName("Hạng thành viên")]
        public LoyaltyTierItemAppDto? CurrentLoyaltyTier { get; set; }

        [DisplayName("Số dư ví")]
        public decimal PrepaidBalance { get; set; }
    }

    [MapFromEntity<Domain.Entities.LoyaltyTier>]
    public class LoyaltyTierItemAppDto : BaseDataAppDto
    {
        [DisplayName("Tên")]
        public string Name { get; set; }

        [DisplayName("Loại")]
        public LoyaltyTierTypes Type { get; set; }

        [DisplayName("Tỷ lệ giảm giá (%)")]
        public decimal DiscountRate { get; set; }

        [DisplayName("Mức chi tiêu tối thiểu")]
        public decimal MinSpendAmount { get; set; }

        [DisplayName("Mức chi tiêu tối đa")]
        public decimal? MaxSpendAmount { get; set; }
    }
}