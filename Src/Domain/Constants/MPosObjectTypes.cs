namespace Core.Domain.Constants
{
    public enum MPosObjectTypes
    {
        [Description("Phiếu thanh toán")]
        [CodeValue("PaymentOrder")]
        PaymentOrder = 1,

        [Description("Yêu cầu nạp tiền")]
        [CodeValue("Deposit")]
        Deposit = 2,
    }
}
