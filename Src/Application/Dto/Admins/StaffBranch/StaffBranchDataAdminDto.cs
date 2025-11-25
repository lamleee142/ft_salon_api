using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.StaffBranch>]
    public class StaffBranchDataAdminDto : StaffBranchItemAdminDto
    {
    }

    [MapFromEntity<Domain.Entities.StaffBranch>]
    public class StaffBranchItemAdminDto : BaseDataAdminDto
    {
        [DisplayName("Chi nhánh")]
        public BranchItemAdminDto? Branch { get; set; }

        [DisplayName("Tỷ lệ hoa hồng (%)")]
        public decimal? CommissionRate { get; set; }
    }
}
