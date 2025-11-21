namespace Core.Domain.Constants
{
    public enum DebtPaymentMethods
    {
        [Description("Ví chính")]
        MainWallet = 1,

        [Description("Ví KM")]
        PromotionWallet = 2,

        [Description("Chuyển khoản qua mã QR")]
        VietQR = 3,
    }
}
