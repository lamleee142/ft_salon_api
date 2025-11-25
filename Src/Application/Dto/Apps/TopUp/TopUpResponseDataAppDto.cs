namespace Core.Application.Dto.Apps
{
    public class TopUpResponseDataAppDto : BaseDto
    {
        [DisplayName("Mã giao dịch")]
        public Guid TransactionId { get; set; }

        [DisplayName("QR Code Base64")]
        public string QrCodeBase64 { get; set; }

        [DisplayName("Nội dung chuyển khoản")]
        public string Content { get; set; }

        [DisplayName("Số tiền")]
        public decimal Amount { get; set; }

        [DisplayName("Thông tin ngân hàng")]
        public BankInfoDataAppDto BankInfo { get; set; }
    }

    public class BankInfoDataAppDto : BaseDto
    {
        [DisplayName("Tên ngân hàng")]
        public string BankName { get; set; }

        [DisplayName("Số tài khoản")]
        public string AccountNumber { get; set; }

        [DisplayName("Tên chủ tài khoản")]
        public string AccountName { get; set; }
    }
}