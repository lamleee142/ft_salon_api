namespace PosFnB.Domain.Entities
{
    [Comment("Sản phẩm")]
    public class Product : StrongEntity<Product>
    {
        [Comment("Mã")]
        [MaxLength(100)]
        public string? Code { get; set; }

        [Comment("Loại")]
        public ProductTypes Type { get; set; }

        [Comment("Trạng thái")]
        public ProductStates State { get; set; }

        [Comment("Mã vạch")]
        [MaxLength(100)]
        public string? Barcode { get; set; }

        [Comment("Tên gọi")]
        [MaxLength(200)]
        public string Name { get; set; }

        [Comment("Tên gọi khi xuất HĐ GTGT")]
        [MaxLength(200)]
        public string? VatInvoiceName { get; set; }

        [Comment("Tên đầy đủ sản phẩm kèm thuộc tính, đơn vị")]
        [MaxLength(1000)]
        public string Fullname { get; set; }

        [Comment("Link ảnh tách nền (Chi tiết)")]
        [Column(TypeName = "text")]
        public string? VectorImageUrl { get; set; }

        [Comment("Link ảnh")]
        [Column(TypeName = "text")]
        public string? ImageUrl { get; set; }

        [Comment("Mô tả")]
        [Column(TypeName = "text")]
        public string? DescriptionHtml { get; set; }

        [Comment("Giá vốn")]
        public decimal? CostPrice { get; set; }

        [Comment("Giá nhập cuối")]
        public decimal? LastPurchasePrice { get; set; }

        [Comment("Giá bán")]
        public decimal? SalePrice { get; set; }

        [Comment("Giá bán trước thuế")]
        public decimal? SalePriceIgnoreTax { get; set; }

        [Comment("Giá bán sau thuế")]
        public decimal? SalePriceIncludeTax { get; set; }

        [Comment("Bán trên POS?")]
        public bool CanSaleOnPos { get; set; }

        [Comment("Tồn kho")]
        public double? StockQuantity { get; set; }

        [Comment("Định mức tồn tối thiểu")]
        public double? StockLimitMin { get; set; }

        [Comment("Định mức tồn tối đa")]
        public double? StockLimitMax { get; set; }

        [Comment("Trọng lượng")]
        public double? Weight { get; set; }

        [Comment("Tên đơn vị")]
        [MaxLength(100)]
        public string? UnitName { get; set; }

        [Comment("Giá trị quy đổi")]
        public int? UnitConversionValue { get; set; }

        [Comment("Ghi chú")]
        [Column(TypeName = "text")]
        public string? Note { get; set; }

        [Comment("Id đơn vị chính")]
        public Guid? MasterUnitId { get; set; }

        [ForeignKey(nameof(MasterUnitId))]
        public virtual Product? Parent { get; set; }

        [Comment("Id nhóm sản phẩm")]
        public Guid? ProductCategoryId { get; set; }

        [ForeignKey(nameof(ProductCategoryId))]
        public virtual ProductCategory? ProductCategory { get; set; }

        [Comment("Id thương hiệu")]
        public Guid? BrandId { get; set; }

        [ForeignKey(nameof(BrandId))]
        public virtual Brand? Brand { get; set; }

        [Comment("Id thuế VAT")]
        public Guid? VatTypeId { get; set; }

        [ForeignKey(nameof(VatTypeId))]
        public virtual VatType? VatType { get; set; }

        [Comment("Id sản phẩm được bán")]
        public Guid? ProductSaleApplyId { get; set; }

        [ForeignKey(nameof(ProductSaleApplyId))]
        public virtual ProductSaleApply? ProductSaleApply { get; set; }

        [Comment("Tag")]
        public string Tag { get; set; }

        [Comment("Số lượng lượt đánh giá")]
        public int? RatingCount { get; set; }

        [Comment("Điếm trung bình sao đánh giá ")]
        public double? AverageRatingPoint { get; set; }

        [Comment("Tên sản phẩm không dấu")]
        public string NameNoAccent { get; set; }

        public NpgsqlTsVector SearchVector { get; set; }

        public virtual IList<ProductSite>? ProductSites { get; set; }

        public virtual IList<ProductMedia>? ProductMedias { get; set; }

        public virtual IList<ProductAttributeValue>? ProductAttributeValues { get; set; }

        public virtual IList<ProductComboItem>? ProductCombos { get; set; }

        public virtual IList<ProductTopping>? ProductToppings { get; set; }

        public virtual IList<Product>? Children { get; set; }

        public virtual IList<SaleOrderItem>? SaleOrderItems { get; set; }

        public virtual IList<PreOrderPromotionCampaignProductItem>? PreOrderPromotionCampaignProductItems { get; set; }

        public virtual IList<PreOrderPromotionCampaignProductDiscountItem>? PreOrderPromotionCampaignProductDiscountItems { get; set; }

        public virtual IList<PreOrderPromotionCampaignGiftProductItem>? PreOrderPromotionCampaignGiftProductItems { get; set; }

        public virtual IList<CouponCampaignProduct>? CouponCampaignProducts { get; set; }

        public virtual IList<ProductCommission>? ProductCommissions { get; set; }

        public virtual IList<ProductComboOptionGroup>? ProductComboOptionGroups { get; set; }

        public virtual IList<Recipe>? MainRecipes { get; set; }

        public virtual IList<Recipe>? SubRecipes { get; set; }

        public virtual IList<ProductComboItem>? ProductComboItems { get; set; }

        public virtual IList<RatingProduct>? RatingProducts { get; set; }

        public virtual IList<VoucherApplyProduct> VoucherApplyProducts { get; set; }

        public virtual IList<VoucherApplyGiftProduct> VoucherApplyGiftProducts { get; set; }

        public virtual IList<VoucherCampaignApplyGiftProduct> VoucherCampaignApplyGiftProducts { get; set; }

        public virtual IList<VoucherCampaignApplyProduct> VoucherCampaignApplyProducts { get; set; }

        public override void Configure(EntityTypeBuilder<Product> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.Barcode).IsUnique();
            builder.HasIndex(x => x.Name);
            builder.HasIndex(x => x.Tag);

            builder.HasGeneratedTsVectorColumn(x => x.SearchVector, "english", x => new { x.Code, x.Barcode, x.Name })
                .HasIndex(x => x.SearchVector)
                .HasMethod("GIN");

            builder.HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.MasterUnitId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(x => x.ProductComboOptionGroups)
                .WithOne(x => x.Product)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
