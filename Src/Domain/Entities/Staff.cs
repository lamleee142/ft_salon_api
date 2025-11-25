namespace Core.Domain.Entities
{
    [Comment("Nhân viên")]
    public class Staff : StrongEntity<Staff>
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

        [Comment("Vai trò")]
        public StaffRoles Role { get; set; }

        [Comment("Trạng thái")]
        public StaffStates State { get; set; }

        [Comment("Ghi chú")]
        [Column(TypeName = "text")]
        public string? Note { get; set; }

        public virtual IList<Shift>? Shifts { get; set; }

        public virtual IList<Booking>? AssignedBookings { get; set; }

        public virtual IList<StaffBranch>? StaffBranches { get; set; }

        public virtual Account? Account { get; set; }

        public override void Configure(EntityTypeBuilder<Staff> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.Name);
        }
    }
}