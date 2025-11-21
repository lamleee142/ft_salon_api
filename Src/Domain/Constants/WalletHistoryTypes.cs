namespace Core.Domain.Constants
{
    public enum WalletHistoryTypes
    {
        [Description("Thanh toán")]
        [CodeValue("Payment")]
        Payment = 1,

        [Description("Chiết khấu")]
        [CodeValue("Discount")]
        Discount = 2,

        [Description("Hoàn tiền")]
        [CodeValue("Refund")]
        Refund = 3,

        [Description("Nạp tiền")]
        [CodeValue("Deposit")]
        Deposit = 4,

        [Description("Rút tiền")]
        [CodeValue("Withdraw")]
        Withdraw = 5,

        [Description("Hết hạn")]
        [CodeValue("Expire")]
        Expire = -1,
    }
}
