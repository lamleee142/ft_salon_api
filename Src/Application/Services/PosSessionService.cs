namespace Rocky.Application.Services
{
    public interface IPosSessionService : IStrongService<PosSession>
    {
        Task<PosSession> Create(PosSessionCreateDataAdminDto input);

        Task<IPaging<PosSessionDataAdminDto>> GetPage(PosSessionFilterAdminDto filter);

        Task<PosSessionDetailDataAdminDto> GetDetail(Guid id);

        Task<PosSession> Update(Guid id, PosSessionUpdateDataAdminDto input);

        Task<PosSession> Delete(Guid id);

        Task<PosSession> Recover(Guid id);

        PosSession? GetFirstOrDefaultByCode(string code);

        Task<bool> IsExistedCode(Guid? id, string code);
    }

    public class PosSessionService : StrongService<PosSession>, IPosSessionService
    {
        private const SettingCodes SettingCode = SettingCodes.POS_SESSION_CODE;

        private const string ShortenName = "CLV";

        public PosSessionService(IDbDataContext db)
            : base(db)
        {
        }

        public IApplicationDbContext Db { get; set; }

        public IdentityContext IdentityContext { get; set; }

        public ISettingService SettingService { get; set; }

        public async Task<PosSession> Create(PosSessionCreateDataAdminDto input)
        {
            if (input.Code.IsNotNullOrEmpty())
            {
                input.Code = input.Code!.ToUpper();
                var posSession = await IsExistedCode(null, input.Code);
                if (posSession)
                    throw new InputDataException($"Mã ca làm việc đã tồn tại");
            }

            return await CreateWithMapper<PosSession>(input, async e =>
            {
                e.Code = await SettingService.GenerateCode(SettingCode, ShortenName, input.Code);
            });
        }

        public async Task<IPaging<PosSessionDataAdminDto>> GetPage(PosSessionFilterAdminDto filter)
        {
            if (filter.Sort == null)
            {
                filter.Sort = new BaseSortingAdminDto
                {
                    Direction = SortingDirections.Descending,
                    ColumnName = "CreateAt",
                };
            }

            return await GetPageByQueryModel<PosSessionDataAdminDto>(filter, filter.Page, filter.Size);
        }

        public async Task<PosSessionDetailDataAdminDto> GetDetail(Guid id)
        {
            return await GetFirstById<PosSessionDetailDataAdminDto>(id);
        }

        public async Task<PosSession> Update(Guid id, PosSessionUpdateDataAdminDto input)
        {
            var posSession = await GetFirstById(id);
            if (input.Code.IsNotNullOrEmpty())
            {
                var posSessionByCode = await IsExistedCode(id, input.Code.ToUpper());
                if (posSessionByCode)
                    throw new InputDataException($"Mã ca làm việc đã tồn tại");
            }

            var code = input.Code.IsNotNullOrEmpty() ? input.Code : posSession.Code;
            return await UpdateWithMapper<PosSession>(
                id,
                input,
                async e =>
                {
                    e.Code = e.Code = await SettingService.GenerateCode(SettingCode, ShortenName, code);
                });
        }

        public async Task<PosSession> Delete(Guid id)
        {
            return await SoftDelete<PosSession>(id);
        }

        public async Task<PosSession> Recover(Guid id)
        {
            return await Restore<PosSession>(id);
        }

        public PosSession? GetFirstOrDefaultByCode(string code)
        {
            var posSession = Db.PosSession.Where(x => x.Code == code).FirstOrDefault();
            return posSession;
        }

        public async Task<bool> IsExistedCode(Guid? id, string code)
        {
            code = code.ToUpper();
            var posSessionByCode = GetFirstOrDefaultByCode(code);

            if (!id.HasValue)
                return posSessionByCode != null;

            var posSessionById = await GetFirstById(id.Value);
            if (posSessionById.Code != code)
                return posSessionByCode != null;

            return false;
        }

        protected async Task<string> GenerateCode(SettingCodes code, string shortenName, string? inputCode)
        {
            var currentCode = await SettingService.GetValue<ulong>(code);
            if (inputCode.IsNotNullOrEmpty())
            {
                string pattern = $@"^{shortenName}\d+$";
                var match = Regex.IsMatch(inputCode, pattern);
                if (match)
                {
                    var numberInputCode = ulong.Parse(inputCode[shortenName.Length..]);
                    if (numberInputCode > currentCode)
                    {
                        await SettingService.UpdateValue(code, numberInputCode.ToString());
                    }
                }

                return inputCode.ToUpper();
            }

            var createCode = currentCode + 1;
            await SettingService.UpdateValue(code, createCode.ToString());
            return $"{shortenName}{createCode.ToString().PadLeft(6, '0')}".ToUpper();
        }
    }
}
