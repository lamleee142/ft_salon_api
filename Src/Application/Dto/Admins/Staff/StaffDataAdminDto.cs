using Core.Domain.Identity;
using TripleSix.Core.Mappers;

namespace Core.Application.Dto.Admins
{
    [MapFromEntity<Domain.Entities.Staff, StaffDataAdminMapAction>]
    public class StaffDataAdminDto : StaffItemAdminDto
    {
        [DisplayName("Số điện thoại")]
        public string? Phone { get; set; }

        [DisplayName("Email")]
        public string? Email { get; set; }

        [DisplayName("Vai trò")]
        public StaffRoles Role { get; set; }

        [DisplayName("Trạng thái")]
        public StaffStates State { get; set; }

        [DisplayName("Danh sách chi nhánh")]
        public List<StaffBranchItemAdminDto>? Branches { get; set; }

        [DisplayName("Ghi chú")]
        public string? Note { get; set; }
    }

    public class StaffDataAdminMapAction : IMappingAction<Domain.Entities.Staff, StaffDataAdminDto>
    {
        public IApplicationDbContext Db { get; set; }

        public IMapper Mapper { get; set; }

        public IdentityContext IdentityContext { get; set; }

        public void Process(Domain.Entities.Staff source, StaffDataAdminDto destination, ResolutionContext context)
        {
            var staffBranches = Db.StaffBranch
                .WhereNotDeleted()
                .Where(x => x.StaffId == source.Id)
                .Include(x => x.Branch)
                .ToList();

            destination.Branches = staffBranches.Any()
                ? Mapper.MapData<List<StaffBranchItemAdminDto>>(staffBranches)
                : null;
        }
    }

    [MapFromEntity<Domain.Entities.Staff>]
    public class StaffItemAdminDto : BaseDataAdminDto
    {
        [DisplayName("Mã")]
        public string? Code { get; set; }

        [DisplayName("Tên")]
        public string Name { get; set; }
    }
}