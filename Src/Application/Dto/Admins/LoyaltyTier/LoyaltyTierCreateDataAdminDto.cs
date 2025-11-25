using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.LoyaltyTier>(
        nameof(Domain.Entities.LoyaltyTier.Code))]
    public class LoyaltyTierCreateDataAdminDto : BaseDto
    {
        [MaxLength(100)]
        [MustTrim]
        [DisplayName("Mã hạng")]
        public string? Code { get; set; }

        [Required]
        [MaxLength(200)]
        [MustTrim]
        [DisplayName("Tên hạng")]
        public string Name { get; set; }

        [Required]
        [DisplayName("Loại")]
        public LoyaltyTierTypes Type { get; set; }

        [Required]
        [MinValue(0)]
        [DisplayName("Mức chi tiêu tối thiểu")]
        public decimal MinSpendAmount { get; set; }

        [MinValue(0)]
        [DisplayName("Mức chi tiêu tối đa")]
        public decimal? MaxSpendAmount { get; set; }

        [Required]
        [MinValue(0)]
        [MaxValue(100)]
        [DisplayName("Tỷ lệ giảm giá (%)")]
        public decimal DiscountRate { get; set; }

        [DisplayName("Mô tả")]
        public string? Description { get; set; }
    }
}