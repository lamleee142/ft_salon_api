namespace Core.Domain.Entities
{
    [Comment("Thiết lập")]
    [PrimaryKey(nameof(Code))]
    public class Setting : BaseEntity<Setting>
    {
        [Comment("Mã định danh")]
        [MaxLength(1000)]
        public string Code { get; set; }

        [Comment("Giá trị")]
        public string? Value { get; set; }

        [Comment("Mô tả")]
        public string? Description { get; set; }

        public override void Configure(EntityTypeBuilder<Setting> builder)
        {
            base.Configure(builder);
        }
    }
}
