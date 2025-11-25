using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.Staff>(
        nameof(Domain.Entities.Staff.Code))]
    public class StaffCreateDataAdminDto : BaseDto
    {
        [MaxLength(100)]
        [MustTrim]
        [DisplayName("Mã nhân viên")]
        public string? Code { get; set; }

        [Required]
        [MaxLength(200)]
        [MustTrim]
        [DisplayName("Tên nhân viên")]
        public string Name { get; set; }

        [MaxLength(20)]
        [DisplayName("Số điện thoại")]
        public string? Phone { get; set; }

        [MaxLength(100)]
        [DisplayName("Email")]
        public string? Email { get; set; }

        [Required]
        [DisplayName("Vai trò")]
        public StaffRoles Role { get; set; }

        [DisplayName("Trạng thái")]
        public StaffStates State { get; set; } = StaffStates.Active;

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }

        [MaxLength(100)]
        [DisplayName("Tên đăng nhập (tự động tạo Account)")]
        public string? Username { get; set; }

        [MaxLength(500)]
        [DisplayName("Mật khẩu (tự động tạo Account)")]
        public string? Password { get; set; }

        [DisplayName("Danh sách chi nhánh")]
        public List<StaffBranchCreateDataAdminDto>? Branches { get; set; }
    }
}