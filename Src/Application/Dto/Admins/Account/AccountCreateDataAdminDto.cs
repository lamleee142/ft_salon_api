using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.Account>]
    public class AccountCreateDataAdminDto : BaseDto
    {
        [Required]
        [MaxLength(100)]
        [MustTrim]
        [DisplayName("Tên đăng nhập")]
        public string Username { get; set; }

        [Required]
        [MaxLength(500)]
        [DisplayName("Mật khẩu")]
        public string Password { get; set; }

        [Required]
        [MaxLength(50)]
        [DisplayName("Vai trò")]
        public string Role { get; set; }

        [DisplayName("Id nhân viên")]
        public Guid? StaffId { get; set; }

        [DisplayName("Id khách hàng")]
        public Guid? CustomerId { get; set; }

        [DisplayName("Trạng thái")]
        public AccountStates State { get; set; } = AccountStates.Active;
    }
}