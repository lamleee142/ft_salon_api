using Core.Application.Dto.Apps;

namespace Core.Application.Services
{
    public interface ILoyaltyAppService : IService
    {
        Task<LoyaltyDataAppDto> GetLoyaltyInfo(Guid customerId);

        Task<IPaging<LoyaltyTransactionDataAppDto>> GetTransactionHistory(Guid customerId, BaseFilterAppDto<PrepaidTransaction> filter);
    }

    public partial class LoyaltyAppService : BaseService, ILoyaltyAppService
    {
        public IApplicationDbContext Db { get; set; }

        public IMapper Mapper { get; set; }

        public async Task<LoyaltyDataAppDto> GetLoyaltyInfo(Guid customerId)
        {
            var customer = await Db.Customer
                .Include(x => x.CurrentLoyaltyTier)
                .Where(x => x.Id == customerId)
                .FirstOrDefaultAsync();

            if (customer == null)
                throw new NotFoundException($"Khách hàng với Id {customerId} không tồn tại");

            var lastTransaction = await Db.PrepaidTransaction
                .Where(x => x.CustomerId == customerId && x.BalanceAfter > 0)
                .OrderByDescending(x => x.CreateAt)
                .FirstOrDefaultAsync();

            var prepaidBalance = lastTransaction?.BalanceAfter ?? 0;

            var loyaltyData = Mapper.MapData<LoyaltyDataAppDto>(customer);
            loyaltyData.PrepaidBalance = prepaidBalance;

            return loyaltyData;
        }

        public async Task<IPaging<LoyaltyTransactionDataAppDto>> GetTransactionHistory(Guid customerId, BaseFilterAppDto<PrepaidTransaction> filter)
        {
            var query = Db.PrepaidTransaction
                .Where(x => x.CustomerId == customerId);

            var result = await filter.ToQueryable(query, null);
            var total = await result.CountAsync();

            var items = await result
                .OrderByDescending(x => x.CreateAt)
                .Skip((filter.Page - 1) * filter.Size)
                .Take(filter.Size)
                .ToListAsync();

            var data = Mapper.MapData<List<LoyaltyTransactionDataAppDto>>(items);

            return new Paging<LoyaltyTransactionDataAppDto>(filter.Page, filter.Size)
            {
                Items = data,
                Total = total,
            };
        }
    }
}