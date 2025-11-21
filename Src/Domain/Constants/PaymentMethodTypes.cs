namespace Core.Domain.Constants
{
    public enum PaymentMethodTypes
    {
        [Description("Thanh toán bằng VietQR")]
        [CodeValue("VietQR")]
        VietQR = 1,

        [Description("Thanh toán khi nhận hàng (COD)")]
        [CodeValue("COD")]
        COD = 2,

        [Description("Công nợ")]
        [CodeValue("Debt")]
        Debt = 3,

        [Description("Kết hợp")]
        [CodeValue("Combine")]
        Combine = 4,

        [Description("Thanh toán bằng ví chính")]
        [CodeValue("MainWallet")]
        MainWallet = 5,

        [Description("Thanh toán bằng ví xu")]
        [CodeValue("PromotionWallet")]
        PromotionWallet = 6,
    }
}
