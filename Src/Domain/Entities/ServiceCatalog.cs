namespace Core.Domain.Entities
{
    [Comment("Dịch vụ/Sản phẩm")]
    public class ServiceCatalog : StrongEntity<ServiceCatalog>
    {
        [Comment("Mã")]
        [MaxLength(100)]
        public string? Code { get; set; }

        [Comment("Tên")]
        [MaxLength(200)]
        public string Name { get; set; }

        [Comment("Mô tả")]
        [Column(TypeName = "text")]
        public string? Description { get; set; }

        [Comment("Giá")]
        public decimal Price { get; set; }

        [Comment("Ngày hiệu lực giá")]
        public DateTime? PriceEffectiveDate { get; set; }

        [Comment("Thời gian thực hiện (phút)")]
        public int? DurationMinutes { get; set; }

        [Comment("Trạng thái")]
        public ServiceCatalogStates State { get; set; }

        [Comment("Id chi nhánh")]
        public Guid? BranchId { get; set; }

        [ForeignKey(nameof(BranchId))]
        public virtual Branch? Branch { get; set; }

        [Comment("Ghi chú")]
        [Column(TypeName = "text")]
        public string? Note { get; set; }

        public virtual IList<BookingServiceItem>? BookingServiceItems { get; set; }

        public override void Configure(EntityTypeBuilder<ServiceCatalog> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.Name);
            builder.HasIndex(x => x.BranchId);
        }
    }
}