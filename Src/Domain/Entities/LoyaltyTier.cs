namespace Core.Domain.Entities
{
    [Comment("Hạng thành viên")]
    public class LoyaltyTier : StrongEntity<LoyaltyTier>
    {
        [Comment("Mã")]
        [MaxLength(100)]
        public string? Code { get; set; }

        [Comment("Tên")]
        [MaxLength(200)]
        public string Name { get; set; }

        [Comment("Loại")]
        public LoyaltyTierTypes Type { get; set; }

        [Comment("Mức chi tiêu tối thiểu")]
        public decimal MinSpendAmount { get; set; }

        [Comment("Mức chi tiêu tối đa")]
        public decimal? MaxSpendAmount { get; set; }

        [Comment("Tỷ lệ giảm giá (%)")]
        public decimal DiscountRate { get; set; }

        [Comment("Mô tả")]
        [Column(TypeName = "text")]
        public string? Description { get; set; }

        public virtual IList<Customer>? Customers { get; set; }

        public override void Configure(EntityTypeBuilder<LoyaltyTier> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.Name);
        }
    }
}