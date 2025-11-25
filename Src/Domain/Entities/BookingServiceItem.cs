namespace Core.Domain.Entities
{
    [Comment("Dịch vụ trong đặt lịch")]
    public class BookingServiceItem : StrongEntity<BookingServiceItem>
    {
        [Comment("Id đặt lịch")]
        public Guid BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public virtual Booking Booking { get; set; }

        [Comment("Id dịch vụ")]
        public Guid ServiceCatalogId { get; set; }

        [ForeignKey(nameof(ServiceCatalogId))]
        public virtual ServiceCatalog ServiceCatalog { get; set; }

        [Comment("Số lượng")]
        public int Quantity { get; set; }

        [Comment("Đơn giá")]
        public decimal UnitPrice { get; set; }

        [Comment("Thành tiền")]
        public decimal Amount { get; set; }

        [Comment("Ghi chú")]
        [MaxLength(500)]
        public string? Note { get; set; }

        public override void Configure(EntityTypeBuilder<BookingServiceItem> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.BookingId);
            builder.HasIndex(x => x.ServiceCatalogId);
        }
    }
}