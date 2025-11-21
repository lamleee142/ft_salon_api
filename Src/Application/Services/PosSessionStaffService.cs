namespace Rocky.Application.Services
{
    public interface IPosSessionStaffService : IStrongService<PosSessionStaff>
    {
        Task<PosSessionStaff> Create(PosSessionStaffCreateDataAdminDto input);

        Task<IPaging<PosSessionStaffDataAdminDto>> GetPage(PosSessionStaffFilterAdminDto filter);

        Task<PosSessionStaffDetailDataAdminDto> GetDetail(Guid id);

        Task<PosSessionStaff> Update(Guid id, PosSessionStaffUpdateDataAdminDto input);

        Task<PosSessionStaff> Delete(Guid id);

        Task<PosSessionStaff> Recover(Guid id);

        PosSessionStaff? GetFirstOrDefaultByPosSessionStaff(Guid posSessionId, Guid staffId);
    }

    public class PosSessionStaffService : StrongService<PosSessionStaff>, IPosSessionStaffService
    {
        public PosSessionStaffService(IDbDataContext db)
            : base(db)
        {
        }

        public IApplicationDbContext Db { get; set; }

        public IdentityContext IdentityContext { get; set; }

        public IStaffService StaffService { get; set; }

        public IPosSessionService PosSessionService { get; set; }

        public async Task<PosSessionStaff> Create(PosSessionStaffCreateDataAdminDto input)
        {
            var posSession = await PosSessionService.GetFirstById(input.PosSessionId);
            var staff = await StaffService.GetFirstById(input.StaffId);
            var posSessionStaff = GetFirstOrDefaultByPosSessionStaff(input.PosSessionId, input.StaffId);
            if (posSessionStaff != null)
            {
                if (posSessionStaff.DeleteAt != null)
                {
                    throw new InputDataException($"Đã thêm nhân viên {staff.Code} vào ca {posSession.Code} trước đó");
                }
            }

            return await CreateWithMapper<PosSessionStaff>(input);
        }

        public async Task<IPaging<PosSessionStaffDataAdminDto>> GetPage(PosSessionStaffFilterAdminDto filter)
        {
            if (filter.Sort == null)
            {
                filter.Sort = new BaseSortingAdminDto
                {
                    Direction = SortingDirections.Descending,
                    ColumnName = "CreateAt",
                };
            }

            return await GetPageByQueryModel<PosSessionStaffDataAdminDto>(filter, filter.Page, filter.Size);
        }

        public async Task<PosSessionStaffDetailDataAdminDto> GetDetail(Guid id)
        {
            return await GetFirstById<PosSessionStaffDetailDataAdminDto>(id);
        }

        public async Task<PosSessionStaff> Update(Guid id, PosSessionStaffUpdateDataAdminDto input)
        {
            return await UpdateWithMapper<PosSessionStaff>(id, input);
        }

        public async Task<PosSessionStaff> Delete(Guid id)
        {
            return await SoftDelete<PosSessionStaff>(id);
        }

        public async Task<PosSessionStaff> Recover(Guid id)
        {
            return await Restore<PosSessionStaff>(id);
        }

        public PosSessionStaff? GetFirstOrDefaultByPosSessionStaff(Guid posSessionId, Guid staffId)
        {
            var posSessionStaff = Db.PosSessionStaff.Where(x => x.PosSessionId == posSessionId & x.StaffId == staffId).FirstOrDefault();
            return posSessionStaff;
        }
    }
}
