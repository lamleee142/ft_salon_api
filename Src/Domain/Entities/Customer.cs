namespace Core.Domain.Entities
{
    [Comment("Khách hàng")]
    public class Customer : StrongEntity<Customer>
    {
        [Comment("Mã")]
        [MaxLength(100)]
        public string? Code { get; set; }

        [Comment("Tên")]
        [MaxLength(200)]
        public string Name { get; set; }

        [Comment("Số điện thoại")]
        [MaxLength(20)]
        public string? Phone { get; set; }

        [Comment("Email")]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Comment("Địa chỉ")]
        [MaxLength(500)]
        public string? Address { get; set; }

        [Comment("Ngày sinh")]
        public DateTime? DateOfBirth { get; set; }

        [Comment("Giới tính")]
        public Genders? Gender { get; set; }

        [Comment("Tổng chi tiêu")]
        public decimal TotalSpent { get; set; }

        [Comment("Id hạng thành viên hiện tại")]
        public Guid? CurrentLoyaltyTierId { get; set; }

        [ForeignKey(nameof(CurrentLoyaltyTierId))]
        public virtual LoyaltyTier? CurrentLoyaltyTier { get; set; }

        [Comment("Mã OTP")]
        [MaxLength(10)]
        public string? OtpCode { get; set; }

        [Comment("Thời gian hết hạn OTP")]
        public DateTime? OtpExpiry { get; set; }

        [Comment("Ghi chú")]
        [Column(TypeName = "text")]
        public string? Note { get; set; }

        public virtual IList<Booking>? Bookings { get; set; }

        public virtual IList<PrepaidTransaction>? PrepaidTransactions { get; set; }

        public virtual Account? Account { get; set; }

        public override void Configure(EntityTypeBuilder<Customer> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.Phone);
            builder.HasIndex(x => x.Email);
        }
    }
}