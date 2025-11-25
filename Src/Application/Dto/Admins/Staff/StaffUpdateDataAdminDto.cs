using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.Staff>(true)]
    public class StaffUpdateDataAdminDto : BaseDto
    {
        [MaxLength(100)]
        [MustTrim]
        [DisplayName("Mã nhân viên")]
        public string? Code { get; set; }

        [MaxLength(200)]
        [MustTrim]
        [DisplayName("Tên nhân viên")]
        public string? Name { get; set; }

        [MaxLength(20)]
        [DisplayName("Số điện thoại")]
        public string? Phone { get; set; }

        [MaxLength(100)]
        [DisplayName("Email")]
        public string? Email { get; set; }

        [DisplayName("Vai trò")]
        public StaffRoles? Role { get; set; }

        [DisplayName("Trạng thái")]
        public StaffStates? State { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }

        [DisplayName("Danh sách chi nhánh")]
        public List<StaffBranchCreateDataAdminDto>? Branches { get; set; }
    }
}