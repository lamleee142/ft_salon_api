using Core.Application.Dto.Apps;

namespace Core.Application.Services
{
    public interface ITopUpAppService : IService
    {
        Task<TopUpResponseDataAppDto> GenerateQr(Guid customerId, TopUpRequestDataAppDto input);

        Task ConfirmTopUp(Guid transactionId, decimal amount, string content);
    }

    public partial class TopUpAppService : BaseService, ITopUpAppService
    {
        public IApplicationDbContext Db { get; set; }

        public IConfiguration Configuration { get; set; }

        public ISettingService SettingService { get; set; }

        public IPrepaidTransactionService PrepaidTransactionService { get; set; }

        public async Task<TopUpResponseDataAppDto> GenerateQr(Guid customerId, TopUpRequestDataAppDto input)
        {
            var customer = await Db.Customer.FirstOrDefaultAsync(x => x.Id == customerId);
            if (customer == null)
                throw new NotFoundException($"Khách hàng với Id {customerId} không tồn tại");

            var transaction = new Dto.Admins.PrepaidTransactionCreateDataAdminDto
            {
                CustomerId = customerId,
                Type = PrepaidTransactionTypes.TopUp,
                Amount = input.Amount,
                Note = "Chờ xác nhận thanh toán",
            };

            var prepaidTransaction = await PrepaidTransactionService.Create(transaction);

            var transactionIdStr = prepaidTransaction.Id.ToString().Replace("-", string.Empty);
            var content = $"NAP{transactionIdStr.Substring(0, Math.Min(8, transactionIdStr.Length)).ToUpper()}";

            var bankInfo = new BankInfoDataAppDto
            {
                BankName = "Vietcombank",
                AccountNumber = "1234567890",
                AccountName = "SALON MANAGEMENT",
            };

            var qrContent = $"2|99|{bankInfo.AccountNumber}|{bankInfo.AccountName}|{input.Amount}|{content}";
            //var qrCodeBase64 = QRHelper.GenerateQRCode(qrContent);
            var qrCodeBase64 = "TEST";

            return new TopUpResponseDataAppDto
            {
                TransactionId = prepaidTransaction.Id,
                QrCodeBase64 = qrCodeBase64,
                Content = content,
                Amount = input.Amount,
                BankInfo = bankInfo,
            };
        }

        public async Task ConfirmTopUp(Guid transactionId, decimal amount, string content)
        {
            var transaction = await Db.PrepaidTransaction
                .Where(x => x.Id == transactionId)
                .FirstOrDefaultAsync();

            if (transaction == null)
                throw new NotFoundException($"Giao dịch với Id {transactionId} không tồn tại");

            if (transaction.Type != PrepaidTransactionTypes.TopUp)
                throw new InputDataException("Giao dịch không phải là nạp tiền");

            if (transaction.Amount != amount)
                throw new InputDataException("Số tiền không khớp");

            var transactionIdStr = transactionId.ToString().Replace("-", string.Empty);
            var expectedContent = $"NAP{transactionIdStr.Substring(0, Math.Min(8, transactionIdStr.Length)).ToUpper()}";
            if (content != expectedContent)
                throw new InputDataException("Nội dung chuyển khoản không khớp");

            var customer = await Db.Customer.FirstOrDefaultAsync(x => x.Id == transaction.CustomerId);
            if (customer == null)
                return;

            if (transaction.BalanceAfter > 0)
            {
                throw new InputDataException("Giao dịch đã được xác nhận");
            }

            var lastTransaction = await Db.PrepaidTransaction
                .Where(x => x.CustomerId == transaction.CustomerId && x.Id != transactionId && x.BalanceAfter > 0)
                .OrderByDescending(x => x.CreateAt)
                .FirstOrDefaultAsync();

            var balanceBefore = lastTransaction?.BalanceAfter ?? 0;
            var balanceAfter = balanceBefore + amount;

            transaction.BalanceBefore = balanceBefore;
            transaction.BalanceAfter = balanceAfter;

            Db.PrepaidTransaction.Update(transaction);
            await Db.SaveChangesAsync();

            // TODO: Send push notification to customer
        }
    }
}