namespace Core.Domain.Entities
{
    [Comment("Tài khoản")]
    public class Account : StrongEntity<Account>
    {
        [Comment("Tên đăng nhập")]
        [MaxLength(100)]
        public string Username { get; set; }

        [Comment("Mật khẩu")]
        [MaxLength(500)]
        public string Password { get; set; }

        [Comment("Vai trò")]
        [MaxLength(50)]
        public string Role { get; set; }

        [Comment("Id nhân viên")]
        public Guid? StaffId { get; set; }

        [ForeignKey(nameof(StaffId))]
        public virtual Staff? Staff { get; set; }

        [Comment("Id khách hàng")]
        public Guid? CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer? Customer { get; set; }

        [Comment("Trạng thái")]
        public AccountStates State { get; set; }

        public override void Configure(EntityTypeBuilder<Account> builder)
        {
            base.Configure(builder);

            builder.HasIndex(x => x.Username).IsUnique();
            builder.HasIndex(x => x.StaffId);
            builder.HasIndex(x => x.CustomerId);
        }
    }
}