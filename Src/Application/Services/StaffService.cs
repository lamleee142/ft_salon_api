using Core.Application.Dto.Admins;

namespace Core.Application.Services
{
    public interface IStaffService : IStrongService<Staff>
    {
        Task<IPaging<TResult>> GetPage<TResult>(StaffFilterAdminDto filter)
            where TResult : class;

        Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class;

        Task<Staff> Create(StaffCreateDataAdminDto input);

        Task<Staff> Update(Guid id, StaffUpdateDataAdminDto input);

        Task<Staff> Delete(Guid id);
    }

    public partial class StaffService : StrongService<Staff>, IStaffService
    {
        private const SettingCodes SettingCode = SettingCodes.STAFF_CODE;

        private const string ShortenName = "NV";

        public StaffService(IDbDataContext db)
            : base(db)
        {
        }

        public IIdentityContext IdentityContext { get; set; }

        public IApplicationDbContext Db { get; set; }

        public ISettingService SettingService { get; set; }

        public IAccountService AccountService { get; set; }

        public async Task<IPaging<TResult>> GetPage<TResult>(StaffFilterAdminDto filter)
            where TResult : class
        {
            if (filter.Sort == null)
            {
                filter.Sort = new BaseSortingAdminDto
                {
                    Direction = SortingDirections.Descending,
                    ColumnName = nameof(Staff.CreateAt),
                };
            }

            return await GetPageByQueryModel<TResult>(filter, filter.Page, filter.Size);
        }

        public async Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class
        {
            return await GetFirstById<TResult>(id);
        }

        public async Task<Staff> Create(StaffCreateDataAdminDto input)
        {
            if (input.Code.IsNotNullOrEmpty())
            {
                input.Code = input.Code!.ToUpper();
            }

            var staff = await CreateWithMapper<Staff>(input, async e =>
            {
                e.Code = await SettingService.GenerateCode(SettingCode, ShortenName, input.Code);
            });

            if (input.Branches != null && input.Branches.Any())
            {
                foreach (var branchDto in input.Branches)
                {
                    var branch = await Db.Branch.FirstOrDefaultAsync(x => x.Id == branchDto.BranchId);
                    if (branch == null)
                        throw new InputDataException($"Chi nhánh với Id {branchDto.BranchId} không tồn tại");

                    var staffBranch = new StaffBranch
                    {
                        StaffId = staff.Id,
                        BranchId = branchDto.BranchId,
                        CommissionRate = branchDto.CommissionRate,
                    };

                    await Db.StaffBranch.AddAsync(staffBranch);
                }
            }

            if (input.Username.IsNotNullOrEmpty() && input.Password.IsNotNullOrEmpty())
            {
                var account = new AccountCreateDataAdminDto
                {
                    Username = input.Username,
                    Password = input.Password,
                    Role = input.Role.GetCodeValue() ?? input.Role.ToString(),
                    StaffId = staff.Id,
                    State = AccountStates.Active,
                };

                await AccountService.Create(account);
            }

            await Db.SaveChangesAsync();
            return staff;
        }

        public async Task<Staff> Update(Guid id, StaffUpdateDataAdminDto input)
        {
            var staff = await GetFirstById(id);
            if (staff == null)
                throw new InputDataException($"Nhân viên với Id {id} không tồn tại");

            await UpdateWithMapper(staff, input);

            if (input.Branches != null)
            {
                var existingStaffBranches = await Db.StaffBranch
                    .Where(x => x.StaffId == staff.Id)
                    .ToListAsync();

                Db.StaffBranch.RemoveRange(existingStaffBranches);

                foreach (var branchDto in input.Branches)
                {
                    var branch = await Db.Branch.FirstOrDefaultAsync(x => x.Id == branchDto.BranchId);
                    if (branch == null)
                        throw new InputDataException($"Chi nhánh với Id {branchDto.BranchId} không tồn tại");

                    var staffBranch = new StaffBranch
                    {
                        StaffId = staff.Id,
                        BranchId = branchDto.BranchId,
                        CommissionRate = branchDto.CommissionRate,
                    };

                    await Db.StaffBranch.AddAsync(staffBranch);
                }
            }

            await Db.SaveChangesAsync();
            return staff;
        }

        public async Task<Staff> Delete(Guid id)
        {
            return await SoftDelete<Staff>(id);
        }
    }
}