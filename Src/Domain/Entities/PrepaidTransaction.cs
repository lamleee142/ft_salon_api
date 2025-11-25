namespace Core.Domain.Entities
{
    [Comment("Giao dịch nạp tiền")]
    public class PrepaidTransaction : StrongEntity<PrepaidTransaction>
    {
        [Comment("Mã")]
        [MaxLength(100)]
        public string? Code { get; set; }

        [Comment("Id khách hàng")]
        public Guid CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; }

        [Comment("Loại giao dịch")]
        public PrepaidTransactionTypes Type { get; set; }

        [Comment("Số tiền")]
        public decimal Amount { get; set; }

        [Comment("Số dư trước")]
        public decimal BalanceBefore { get; set; }

        [Comment("Số dư sau")]
        public decimal BalanceAfter { get; set; }

        [Comment("Ghi chú")]
        [Column(TypeName = "text")]
        public string? Note { get; set; }

        public override void Configure(EntityTypeBuilder<PrepaidTransaction> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.CustomerId);
        }
    }
}