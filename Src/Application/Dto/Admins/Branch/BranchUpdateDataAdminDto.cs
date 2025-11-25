using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.Branch>(true)]
    public class BranchUpdateDataAdminDto : BaseDto
    {
        [MaxLength(100)]
        [MustTrim]
        [DisplayName("Mã chi nhánh")]
        public string? Code { get; set; }

        [MaxLength(200)]
        [MustTrim]
        [DisplayName("Tên chi nhánh")]
        public string? Name { get; set; }

        [MaxLength(500)]
        [DisplayName("Địa chỉ")]
        public string? Address { get; set; }

        [MaxLength(20)]
        [DisplayName("Số điện thoại")]
        public string? Phone { get; set; }

        [MaxLength(100)]
        [DisplayName("Email")]
        public string? Email { get; set; }

        [DisplayName("Trạng thái")]
        public BranchStates? State { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}