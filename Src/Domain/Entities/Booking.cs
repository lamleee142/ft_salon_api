namespace Core.Domain.Entities
{
    [Comment("Đặt lịch")]
    public class Booking : StrongEntity<Booking>
    {
        [Comment("Mã")]
        [MaxLength(100)]
        public string? Code { get; set; }

        [Comment("Ngày giờ đặt lịch")]
        public DateTime BookingDateTime { get; set; }

        [Comment("Trạng thái")]
        public BookingStates State { get; set; }

        [Comment("Loại")]
        public bool IsWalkIn { get; set; }

        [Comment("Id khách hàng")]
        public Guid? CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer? Customer { get; set; }

        [Comment("Id chi nhánh")]
        public Guid BranchId { get; set; }

        [ForeignKey(nameof(BranchId))]
        public virtual Branch Branch { get; set; }

        [Comment("Id nhân viên được phân công")]
        public Guid? AssignedStaffId { get; set; }

        [ForeignKey(nameof(AssignedStaffId))]
        public virtual Staff? AssignedStaff { get; set; }

        [Comment("Tổng tiền")]
        public decimal TotalAmount { get; set; }

        [Comment("Giảm giá")]
        public decimal DiscountAmount { get; set; }

        [Comment("Tổng tiền sau giảm giá")]
        public decimal FinalAmount { get; set; }

        [Comment("Thời gian check-in")]
        public DateTime? CheckInTime { get; set; }

        [Comment("Thời gian bắt đầu")]
        public DateTime? StartTime { get; set; }

        [Comment("Thời gian kết thúc")]
        public DateTime? EndTime { get; set; }

        [Comment("Thời gian no-show")]
        public DateTime? NoShowTime { get; set; }

        [Comment("Ghi chú")]
        [Column(TypeName = "text")]
        public string? Note { get; set; }

        public virtual IList<BookingServiceItem>? BookingServiceItems { get; set; }

        public virtual Payment? Payment { get; set; }

        public override void Configure(EntityTypeBuilder<Booking> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.CustomerId);
            builder.HasIndex(x => x.BranchId);
            builder.HasIndex(x => x.AssignedStaffId);
            builder.HasIndex(x => x.BookingDateTime);
        }
    }
}