using Core.Application.Dto.Admins;

namespace Core.Application.Services
{
    public interface IShiftService : IStrongService<Shift>
    {
        Task<IPaging<TResult>> GetPage<TResult>(ShiftFilterAdminDto filter)
            where TResult : class;

        Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class;

        Task<Shift> Create(ShiftCreateDataAdminDto input);

        Task<Shift> Update(Guid id, ShiftUpdateDataAdminDto input);

        Task<Shift> Delete(Guid id);
    }

    public partial class ShiftService : StrongService<Shift>, IShiftService
    {
        private const SettingCodes SettingCode = SettingCodes.SHIFT_CODE;

        private const string ShortenName = "CA";

        public ShiftService(IDbDataContext db)
            : base(db)
        {
        }

        public IIdentityContext IdentityContext { get; set; }

        public IApplicationDbContext Db { get; set; }

        public ISettingService SettingService { get; set; }

        public async Task<IPaging<TResult>> GetPage<TResult>(ShiftFilterAdminDto filter)
            where TResult : class
        {
            return await GetPageByQueryModel<TResult>(filter, filter.Page, filter.Size);
        }

        public async Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class
        {
            return await GetFirstById<TResult>(id);
        }

        public async Task<Shift> Create(ShiftCreateDataAdminDto input)
        {
            //if (input.Code.IsNotNullOrEmpty())
            //{
            //    input.Code = input.Code!.ToUpper();
            //}

            var branch = await Db.Branch.FirstOrDefaultAsync(x => x.Id == input.BranchId);
            if (branch == null)
                throw new InputDataException($"Chi nhánh với Id {input.BranchId} không tồn tại");

            var staff = await Db.Staff.FirstOrDefaultAsync(x => x.Id == input.StaffId);
            if (staff == null)
                throw new InputDataException($"Nhân viên với Id {input.StaffId} không tồn tại");

            if (input.StartTime >= input.EndTime)
                throw new InputDataException("Thời gian bắt đầu phải nhỏ hơn thời gian kết thúc");

            var shift = await CreateWithMapper<Shift>(input, async e =>
            {
                e.Code = await SettingService.GenerateCode(SettingCode, ShortenName, null);
            });
            return shift;
        }

        public async Task<Shift> Update(Guid id, ShiftUpdateDataAdminDto input)
        {
            var shift = await GetFirstById(id);
            if (shift == null)
                throw new InputDataException($"Ca làm việc với Id {id} không tồn tại");

            if (input.BranchId.HasValue)
            {
                var branch = await Db.Branch.FirstOrDefaultAsync(x => x.Id == input.BranchId.Value);
                if (branch == null)
                    throw new InputDataException($"Chi nhánh với Id {input.BranchId.Value} không tồn tại");
            }

            if (input.StaffId.HasValue)
            {
                var staff = await Db.Staff.FirstOrDefaultAsync(x => x.Id == input.StaffId.Value);
                if (staff == null)
                    throw new InputDataException($"Nhân viên với Id {input.StaffId.Value} không tồn tại");
            }

            if (input.StartTime.HasValue && input.EndTime.HasValue && input.StartTime >= input.EndTime)
                throw new InputDataException("Thời gian bắt đầu phải nhỏ hơn thời gian kết thúc");

            await UpdateWithMapper(shift, input);
            return shift;
        }

        public async Task<Shift> Delete(Guid id)
        {
            return await SoftDelete<Shift>(id);
        }
    }
}