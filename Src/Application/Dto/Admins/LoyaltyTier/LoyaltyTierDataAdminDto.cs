using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.LoyaltyTier>]
    public class LoyaltyTierDataAdminDto : LoyaltyTierItemAdminDto
    {
        [DisplayName("Mức chi tiêu tối thiểu")]
        public decimal MinSpendAmount { get; set; }

        [DisplayName("Mức chi tiêu tối đa")]
        public decimal? MaxSpendAmount { get; set; }

        [DisplayName("Tỷ lệ giảm giá (%)")]
        public decimal DiscountRate { get; set; }

        [DisplayName("Mô tả")]
        public string? Description { get; set; }
    }

    [MapFromEntity<Domain.Entities.LoyaltyTier>]
    public class LoyaltyTierItemAdminDto : BaseDataAdminDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Tên")]
        public string Name { get; set; }

        [DisplayName("Loại")]
        public LoyaltyTierTypes Type { get; set; }
    }
}