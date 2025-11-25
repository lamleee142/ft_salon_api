using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapToEntity<Domain.Entities.Branch>(
        nameof(Domain.Entities.Branch.Code))]
    public class BranchCreateDataAdminDto : BaseDto
    {
        //[MaxLength(100)]
        //[MustTrim]
        //[DisplayName("Mã chi nhánh")]
        //public string? Code { get; set; }

        [Required]
        [MaxLength(200)]
        [MustTrim]
        [DisplayName("Tên chi nhánh")]
        public string Name { get; set; }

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
        public BranchStates State { get; set; } = BranchStates.Active;

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }
}