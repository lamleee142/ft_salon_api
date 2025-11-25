namespace Core.Domain.Entities
{
    [Comment("Chi nhánh")]
    public class Branch : StrongEntity<Branch>
    {
        [Comment("Mã")]
        [MaxLength(100)]
        public string? Code { get; set; }

        [Comment("Tên")]
        [MaxLength(200)]
        public string Name { get; set; }

        [Comment("Địa chỉ")]
        [MaxLength(500)]
        public string? Address { get; set; }

        [Comment("Số điện thoại")]
        [MaxLength(20)]
        public string? Phone { get; set; }

        [Comment("Email")]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Comment("Trạng thái")]
        public BranchStates State { get; set; }

        [Comment("Ghi chú")]
        [Column(TypeName = "text")]
        public string? Note { get; set; }

        public virtual IList<ServiceCatalog>? ServiceCatalogs { get; set; }

        public virtual IList<StaffBranch>? StaffBranches { get; set; }

        public virtual IList<Shift>? Shifts { get; set; }

        public virtual IList<Booking>? Bookings { get; set; }

        public override void Configure(EntityTypeBuilder<Branch> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.Code).IsUnique();
            builder.HasIndex(x => x.Name);
        }
    }
}