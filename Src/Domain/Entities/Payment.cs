namespace Core.Domain.Entities
{
    [Comment("Thanh toán")]
    public class Payment : StrongEntity<Payment>
    {
        [Comment("Mã")]
        [MaxLength(100)]
        public string? Code { get; set; }

        [Comment("Id đặt lịch")]
        public Guid BookingId { get; set; }

        [ForeignKey(nameof(BookingId))]
        public virtual Booking Booking { get; set; }

        [Comment("Tổng tiền")]
        public decimal TotalAmount { get; set; }

        [Comment("Số tiền đã thanh toán")]
        public decimal PaidAmount { get; set; }

        [Comment("Số tiền còn lại")]
        public decimal RemainingAmount { get; set; }

        [Comment("Phương thức thanh toán")]
        public PaymentMethodTypes PaymentMethod { get; set; }

        [Comment("Trạng thái")]
        public PaymentStates State { get; set; }

        [Comment("Thời gian thanh toán")]
        public DateTime? PaidAt { get; set; }

        [Comment("Ghi chú")]
        [Column(TypeName = "text")]
        public string? Note { get; set; }

        public override void Configure(EntityTypeBuilder<Payment> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.BookingId);
        }
    }
}