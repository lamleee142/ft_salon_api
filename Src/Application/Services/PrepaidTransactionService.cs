using Core.Application.Dto.Admins;

namespace Core.Application.Services
{
    public interface IPrepaidTransactionService : IStrongService<PrepaidTransaction>
    {
        Task<PrepaidTransaction> Create(PrepaidTransactionCreateDataAdminDto input);

        Task<IPaging<TResult>> GetPage<TResult>(BaseFilterAdminDto<PrepaidTransaction> filter)
            where TResult : class;
    }

    public partial class PrepaidTransactionService : StrongService<PrepaidTransaction>, IPrepaidTransactionService
    {
        private const SettingCodes SettingCode = SettingCodes.PREPAID_TRANSACTION_CODE;

        private const string ShortenName = "NT";

        public PrepaidTransactionService(IDbDataContext db)
            : base(db)
        {
        }

        public IIdentityContext IdentityContext { get; set; }

        public IApplicationDbContext Db { get; set; }

        public ISettingService SettingService { get; set; }

        public ICustomerService CustomerService { get; set; }

        public async Task<PrepaidTransaction> Create(PrepaidTransactionCreateDataAdminDto input)
        {
            var customer = await Db.Customer.FirstOrDefaultAsync(x => x.Id == input.CustomerId);
            if (customer == null)
                throw new InputDataException($"Khách hàng với Id {input.CustomerId} không tồn tại");

            var lastTransaction = await Db.PrepaidTransaction
                .Where(x => x.CustomerId == input.CustomerId)
                .OrderByDescending(x => x.CreateAt)
                .FirstOrDefaultAsync();

            var lastConfirmedTransaction = await Db.PrepaidTransaction
                .Where(x => x.CustomerId == input.CustomerId && x.BalanceAfter > 0)
                .OrderByDescending(x => x.CreateAt)
                .FirstOrDefaultAsync();

            var balanceBefore = lastConfirmedTransaction?.BalanceAfter ?? 0;
            var balanceAfter = balanceBefore;

            if (input.Type == PrepaidTransactionTypes.TopUp)
            {
                balanceAfter = 0;
            }
            else if (input.Type == PrepaidTransactionTypes.Usage)
            {
                if (balanceBefore < input.Amount)
                    throw new InputDataException("Số dư không đủ để thực hiện giao dịch");
                balanceAfter = balanceBefore - input.Amount;
            }
            else if (input.Type == PrepaidTransactionTypes.Refund)
            {
                balanceAfter = balanceBefore + input.Amount;
            }

            var transaction = await CreateWithMapper<PrepaidTransaction>(input, async e =>
            {
                e.Code = await SettingService.GenerateCode(SettingCode, ShortenName, null);
                e.BalanceBefore = balanceBefore;
                e.BalanceAfter = balanceAfter;
            });

            return transaction;
        }

        public async Task<IPaging<TResult>> GetPage<TResult>(BaseFilterAdminDto<PrepaidTransaction> filter)
            where TResult : class
        {
            return await GetPageByQueryModel<TResult>(filter, filter.Page, filter.Size);
        }
    }
}