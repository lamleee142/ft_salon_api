namespace PosFnB.Domain.Entities
{
    [Comment("Nhóm sản phẩm")]
    public class ProductCategory : StrongEntity<ProductCategory>
    {
        [Comment("Mã")]
        [MaxLength(100)]
        public string? Code { get; set; }

        [Comment("Tên gọi")]
        [MaxLength(200)]
        public string Name { get; set; }

        //[Comment("Loại")]
        //public ProductCategoryTypes Type { get; set; }

        [Comment("Id nhóm sản phẩm cha")]
        public Guid? ParentId { get; set; }

        [ForeignKey(nameof(ParentId))]
        public virtual ProductCategory? Parent { get; set; }

        [Comment("Cấp độ phân cấp")]
        public int HierarchyLevel { get; set; }

        public virtual IList<Product>? Products { get; set; }

        public virtual IList<ProductCategory>? Children { get; set; }

        public virtual IList<CouponCampaignProductCategory>? CouponCampaignProductCategories { get; set; }

        public override void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.Name);

            builder.HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
