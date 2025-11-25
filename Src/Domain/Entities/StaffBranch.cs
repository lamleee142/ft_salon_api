namespace Core.Domain.Entities
{
    [Comment("Nhân viên - Chi nhánh")]
    public class StaffBranch : StrongEntity<StaffBranch>
    {
        [Comment("Id nhân viên")]
        public Guid StaffId { get; set; }

        [ForeignKey(nameof(StaffId))]
        public virtual Staff Staff { get; set; }

        [Comment("Id chi nhánh")]
        public Guid BranchId { get; set; }

        [ForeignKey(nameof(BranchId))]
        public virtual Branch Branch { get; set; }

        [Comment("Tỷ lệ hoa hồng tại chi nhánh này (%)")]
        public decimal? CommissionRate { get; set; }

        public override void Configure(EntityTypeBuilder<StaffBranch> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => new { x.StaffId, x.BranchId }).IsUnique();
            builder.HasIndex(x => x.StaffId);
            builder.HasIndex(x => x.BranchId);
        }
    }
}