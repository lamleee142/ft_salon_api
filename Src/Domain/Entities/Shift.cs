namespace Core.Domain.Entities
{
    [Comment("Ca làm việc")]
    public class Shift : StrongEntity<Shift>
    {
        [Comment("Mã")]
        [MaxLength(100)]
        public string? Code { get; set; }

        [Comment("Tên ca")]
        [MaxLength(200)]
        public string Name { get; set; }

        [Comment("Thời gian bắt đầu")]
        public TimeOnly StartTime { get; set; }

        [Comment("Thời gian kết thúc")]
        public TimeOnly EndTime { get; set; }

        [Comment("Ngày làm việc")]
        public DateOnly WorkDate { get; set; }

        [Comment("Trạng thái")]
        public ShiftStates State { get; set; }

        [Comment("Id chi nhánh")]
        public Guid BranchId { get; set; }

        [ForeignKey(nameof(BranchId))]
        public virtual Branch Branch { get; set; }

        [Comment("Id nhân viên")]
        public Guid StaffId { get; set; }

        [ForeignKey(nameof(StaffId))]
        public virtual Staff Staff { get; set; }

        [Comment("Ghi chú")]
        [Column(TypeName = "text")]
        public string? Note { get; set; }

        public override void Configure(EntityTypeBuilder<Shift> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.BranchId);
            builder.HasIndex(x => x.StaffId);
            builder.HasIndex(x => x.WorkDate);
        }
    }
}