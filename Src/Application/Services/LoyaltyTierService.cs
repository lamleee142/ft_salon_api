using Core.Application.Dto.Admins;

namespace Core.Application.Services
{
    public interface ILoyaltyTierService : IStrongService<LoyaltyTier>
    {
        Task<IPaging<TResult>> GetPage<TResult>(BaseFilterAdminDto<LoyaltyTier> filter)
            where TResult : class;

        Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class;

        Task<LoyaltyTier> Create(LoyaltyTierCreateDataAdminDto input);

        Task<LoyaltyTier> Update(Guid id, LoyaltyTierUpdateDataAdminDto input);

        Task<LoyaltyTier> Delete(Guid id);
    }

    public partial class LoyaltyTierService : StrongService<LoyaltyTier>, ILoyaltyTierService
    {
        private const SettingCodes SettingCode = SettingCodes.LOYALTY_TIER_CODE;

        private const string ShortenName = "HTV";

        public LoyaltyTierService(IDbDataContext db)
            : base(db)
        {
        }

        public IIdentityContext IdentityContext { get; set; }

        public IApplicationDbContext Db { get; set; }

        public ISettingService SettingService { get; set; }

        public async Task<IPaging<TResult>> GetPage<TResult>(BaseFilterAdminDto<LoyaltyTier> filter)
            where TResult : class
        {
            return await GetPageByQueryModel<TResult>(filter, filter.Page, filter.Size);
        }

        public async Task<TResult> GetDetail<TResult>(Guid id)
            where TResult : class
        {
            return await GetFirstById<TResult>(id);
        }

        public async Task<LoyaltyTier> Create(LoyaltyTierCreateDataAdminDto input)
        {
            if (input.Code.IsNotNullOrEmpty())
            {
                input.Code = input.Code!.ToUpper();
            }

            var loyaltyTier = await CreateWithMapper<LoyaltyTier>(input, async e =>
            {
                e.Code = await SettingService.GenerateCode(SettingCode, ShortenName, input.Code);
            });
            return loyaltyTier;
        }

        public async Task<LoyaltyTier> Update(Guid id, LoyaltyTierUpdateDataAdminDto input)
        {
            var loyaltyTier = await GetFirstById(id);
            if (loyaltyTier == null)
                throw new InputDataException($"Hạng thành viên với Id {id} không tồn tại");

            await UpdateWithMapper(loyaltyTier, input);
            return loyaltyTier;
        }

        public async Task<LoyaltyTier> Delete(Guid id)
        {
            return await SoftDelete<LoyaltyTier>(id);
        }
    }
}