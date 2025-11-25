using Core.Application.Dto.Admins;

namespace Core.Application.Services
{
    public interface IBranchService : IStrongService<Branch>
    {
        Task<IPaging<TResult>> GetPage<TResult>(BranchFilterAdminDto filter)
            where TResult : class;

        Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class;

        Task<Branch> Create(BranchCreateDataAdminDto input);

        Task<Branch> Update(Guid id, BranchUpdateDataAdminDto input);

        Task<Branch> Delete(BranchDeleteDataAdminDto input);

        Task<Branch> Active(BranchActiveDataAdminDto input);

        Task<Branch> Inactive(BranchInActiveDataAdminDto input);

        Task<bool> IsExistedCode(Guid? id, string code);

        Task<Branch?> GetFirstOrDefaultByCode(string code);
    }

    public partial class BranchService : StrongService<Branch>, IBranchService
    {
        private const SettingCodes SettingCode = SettingCodes.SITE_CODE;

        private const string ShortenName = "CN";

        public BranchService(IDbDataContext db)
            : base(db)
        {
        }

        public IIdentityContext IdentityContext { get; set; }

        public IApplicationDbContext Db { get; set; }

        public ISettingService SettingService { get; set; }

        public async Task<IPaging<TResult>> GetPage<TResult>(BranchFilterAdminDto filter)
            where TResult : class
        {
            if (filter.Sort == null)
            {
                filter.Sort = new BaseSortingAdminDto
                {
                    Direction = SortingDirections.Descending,
                    ColumnName = nameof(Branch.CreateAt),
                };
            }

            return await GetPageByQueryModel<TResult>(filter, filter.Page, filter.Size);
        }

        public async Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class
        {
            return await GetFirstById<TResult>(id);
        }

        public async Task<Branch> Create(BranchCreateDataAdminDto input)
        {
            //if (input.Code.IsNotNullOrEmpty())
            //{
            //    input.Code = input.Code!.ToUpper();
            //    var branchByCode = await IsExistedCode(null, input.Code);
            //    if (branchByCode)
            //        throw new InputDataException($"Mã chi nhánh đã tồn tại");
            //}

            var branch = await CreateWithMapper<Branch>(input, async e =>
            {
                e.Code = await SettingService.GenerateCode(SettingCode, ShortenName, null);
            });
            return branch;
        }

        public async Task<Branch> Update(Guid id, BranchUpdateDataAdminDto input)
        {
            var branch = await GetFirstById(id);
            if (branch == null)
                throw new InputDataException($"Chi nhánh với Id {id} không tồn tại");

            var originalCode = input.Code;

            input.Name ??= branch.Name;
            input.Code ??= branch.Code;
            input.State ??= branch.State;

            if (originalCode.IsNotNullOrEmpty() && originalCode != branch.Code)
            {
                input.Code = originalCode.ToUpper();
                var branchByCode = await IsExistedCode(id, input.Code);
                if (branchByCode)
                    throw new InputDataException($"Mã chi nhánh đã tồn tại");
            }
            else if (input.Code.IsNotNullOrEmpty())
            {
                input.Code = input.Code.ToUpper();
            }

            await UpdateWithMapper(branch, input);
            return branch;
        }

        public async Task<Branch> Delete(BranchDeleteDataAdminDto input)
        {
            return await SoftDelete<Branch>(input.BranchId);
        }

        public async Task<Branch> Active(BranchActiveDataAdminDto input)
        {
            var branch = await GetFirstById(input.BranchId);
            if (branch == null)
                throw new InputDataException($"Chi nhánh với Id {input.BranchId} không tồn tại");

            branch.State = BranchStates.Active;
            await Db.SaveChangesAsync();
            return await Update(branch);
        }

        public async Task<Branch> Inactive(BranchInActiveDataAdminDto input)
        {
            var branch = await GetFirstById(input.BranchId);
            if (branch == null)
                throw new InputDataException($"Chi nhánh với Id {input.BranchId} không tồn tại");

            branch.State = BranchStates.Inactive;
            await Db.SaveChangesAsync();
            return await Update(branch);
        }

        public async Task<Branch?> GetFirstOrDefaultByCode(string code)
        {
            var branch = await Db.Branch.Where(x => x.Code == code).FirstOrDefaultAsync();
            return branch;
        }

        public async Task<bool> IsExistedCode(Guid? id, string code)
        {
            code = code.ToUpper();
            var branchByCode = await GetFirstOrDefaultByCode(code);
            if (!id.HasValue)
                return branchByCode != null;
            return branchByCode != null && branchByCode.Id != id.Value;
        }
    }
}