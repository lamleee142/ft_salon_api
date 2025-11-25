using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.Branch>]
    public class BranchDataAdminDto : BranchItemAdminDto
    {
        [DisplayName("Địa chỉ")]
        public string? Address { get; set; }

        [DisplayName("Số điện thoại")]
        public string? Phone { get; set; }

        [DisplayName("Email")]
        public string? Email { get; set; }

        [DisplayName("Trạng thái")]
        public BranchStates State { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }

    [MapFromEntity<Domain.Entities.Branch>]
    public class BranchItemAdminDto : BaseDataAdminDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Tên")]
        public string Name { get; set; }
    }
}